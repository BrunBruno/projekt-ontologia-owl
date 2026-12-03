using ontology_backend.DTOs;
using VDS.RDF;
using VDS.RDF.Parsing;
using VDS.RDF.Query;
using VDS.RDF.Query.Inference;

namespace ontology_backend.Services;

public class OntologyService {
	private readonly IGraph _graph;
	private readonly SparqlQueryParser _parser = new();

	public OntologyService(IConfiguration configuration, IWebHostEnvironment env) {
		_graph = new Graph();
		var relativePath = configuration["OntologySettings:FilePath"] ?? "OntologyFiles/ai-compliance.owl";
		var fullPath = Path.Combine(env.ContentRootPath, relativePath);

		if (File.Exists(fullPath)) {
			// RdfXmlParser obsługuje standardowe pliki .owl wyeksportowane z Protégé jako RDF/XML
			var rdfXmlParser = new RdfXmlParser();
			rdfXmlParser.Load(_graph, fullPath);

			// Uruchomienie wbudowanego wnioskowania RDFS (dziedziczenie klas, subPropertyOf itp.)
			var reasoner = new RdfsReasoner();
			reasoner.Initialise(_graph);
			reasoner.Apply(_graph);
		} else {
			throw new FileNotFoundException($"Nie znaleziono pliku ontologii pod ścieżką: {fullPath}");
		}
	}

	public List<OntologyNodeDto> GetClasses() {
		const string sparql = @"
            PREFIX owl: <http://www.w3.org/2002/07/owl#>
            PREFIX rdfs: <http://www.w3.org/2000/01/rdf-schema#>
            SELECT DISTINCT ?class ?comment WHERE {
                ?class a owl:Class .
                FILTER(!isBlank(?class))
                OPTIONAL { ?class rdfs:comment ?comment }
            }";

		return ExecuteNodeQuery(sparql, "class", "Class");
	}

	public List<OntologyNodeDto> GetProperties() {
		const string sparql = @"
            PREFIX owl: <http://www.w3.org/2002/07/owl#>
            PREFIX rdfs: <http://www.w3.org/2000/01/rdf-schema#>
            SELECT DISTINCT ?prop ?comment WHERE {
                { ?prop a owl:ObjectProperty } UNION { ?prop a owl:DatatypeProperty }
                FILTER(!isBlank(?prop))
                OPTIONAL { ?prop rdfs:comment ?comment }
            }";

		return ExecuteNodeQuery(sparql, "prop", "Property");
	}

	// Pobiera z ontologii obowiązki (lub komentarze/etykiety) powiązane z daną kategorią ryzyka
	public List<string> GetObligationsForRisk(string riskCategoryName) {
		var sparql = $@"
            PREFIX rdfs: <http://www.w3.org/2000/01/rdf-schema#>
            SELECT DISTINCT ?obligation ?label ?comment WHERE {{
                ?risk ?predicate ?obligation .
                FILTER(CONTAINS(LCASE(STR(?risk)), ""{riskCategoryName.ToLower()}""))
                FILTER(CONTAINS(LCASE(STR(?predicate)), ""requiresobligation""))
                OPTIONAL {{ ?obligation rdfs:label ?label }}
                OPTIONAL {{ ?obligation rdfs:comment ?comment }}
            }}";

		var results = new List<string>();
		var query = _parser.ParseFromString(sparql);
		if (_graph.ExecuteQuery(query) is SparqlResultSet resultSet) {
			foreach (var row in resultSet) {
				var label = row.HasValue("label") ? row["label"]?.ToString() : null;
				var comment = row.HasValue("comment") ? row["comment"]?.ToString() : null;
				var uriName = ExtractLocalName(row["obligation"].ToString());

				// Wybiera najbardziej czytelny opis obowiązku z pliku OWL
				var text = !string.IsNullOrWhiteSpace(label) ? label : uriName;
				if (!string.IsNullOrWhiteSpace(comment))
					text += $" ({comment})";

				results.Add(text);
			}
		}

		return results;
	}

	private List<OntologyNodeDto> ExecuteNodeQuery(string sparql, string varName, string nodeType) {
		var list = new List<OntologyNodeDto>();
		var query = _parser.ParseFromString(sparql);

		if (_graph.ExecuteQuery(query) is SparqlResultSet resultSet) {
			foreach (var row in resultSet) {
				var uri = row[varName].ToString();
				var comment = row.HasValue("comment") ? row["comment"]?.ToString() : null;

				list.Add(new OntologyNodeDto
				{
					Uri = uri,
					Name = ExtractLocalName(uri),
					Type = nodeType,
					Description = comment
				});
			}
		}

		return list;
	}

	private static string ExtractLocalName(string uri) {
		var hashIndex = uri.LastIndexOf('#');
		if (hashIndex >= 0 && hashIndex < uri.Length - 1)
			return uri[(hashIndex + 1)..];

		var slashIndex = uri.LastIndexOf('/');
		return slashIndex >= 0 && slashIndex < uri.Length - 1 ? uri[(slashIndex + 1)..] : uri;
	}
}