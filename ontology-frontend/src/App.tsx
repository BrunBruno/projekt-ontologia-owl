import { useEffect, useState } from "react";
import { apiService } from "./services/apiService";
import type {
  AiSystem,
  AnalysisResultDto,
  CreateAiSystemDto,
  OntologyNodeDto,
} from "./types/api";
import "./App.css";

type Tab = "systems" | "create" | "ontology";

export function App() {
  const [activeTab, setActiveTab] = useState<Tab>("systems");
  const [systems, setSystems] = useState<AiSystem[]>([]);
  const [selectedResult, setSelectedResult] =
    useState<AnalysisResultDto | null>(null);

  const [classes, setClasses] = useState<OntologyNodeDto[]>([]);
  const [properties, setProperties] = useState<OntologyNodeDto[]>([]);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Stan formularza
  const [form, setForm] = useState<CreateAiSystemDto>({
    name: "",
    description: "",
    domainArea: "HR / Rekrutacja",
    dataType: "PersonalData",
  });

  useEffect(() => {
    loadSystems();
  }, []);

  const loadSystems = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await apiService.getSystems();
      setSystems(data);
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const loadOntology = async () => {
    try {
      setLoading(true);
      setError(null);
      const [cls, props] = await Promise.all([
        apiService.getOntologyClasses(),
        apiService.getOntologyProperties(),
      ]);
      setClasses(cls);
      setProperties(props);
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleTabChange = (tab: Tab) => {
    setActiveTab(tab);
    setError(null);
    if (tab === "systems") loadSystems();
    if (tab === "ontology") loadOntology();
  };

  const handleCreateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.name.trim()) return;

    try {
      setLoading(true);
      setError(null);
      const created = await apiService.createSystem(form);
      // Od razu uruchamiamy analizę dla nowo dodanego systemu
      const result = await apiService.analyzeSystem(created.id);
      setSelectedResult(result);
      setForm({
        name: "",
        description: "",
        domainArea: "HR / Rekrutacja",
        dataType: "PersonalData",
      });
      await loadSystems();
      setActiveTab("systems");
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleAnalyze = async (id: number) => {
    try {
      setLoading(true);
      setError(null);
      const result = await apiService.analyzeSystem(id);
      setSelectedResult(result);
      await loadSystems();
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id: number) => {
    try {
      await apiService.deleteSystem(id);
      if (selectedResult?.aiSystemId === id) setSelectedResult(null);
      await loadSystems();
    } catch (err: any) {
      setError(err.message);
    }
  };

  return (
    <div className="container">
      <header className="header">
        <h1>
          Ocena zgodności systemów AI (AI Act & RODO) oparta o ontologię OWL 2
        </h1>
        <nav className="nav">
          <button
            className={activeTab === "systems" ? "active" : ""}
            onClick={() => handleTabChange("systems")}
          >
            Systemy AI i Analizy ({systems.length})
          </button>
          <button
            className={activeTab === "create" ? "active" : ""}
            onClick={() => handleTabChange("create")}
          >
            + Dodaj system AI
          </button>
          <button
            className={activeTab === "ontology" ? "active" : ""}
            onClick={() => handleTabChange("ontology")}
          >
            Przeglądarka Ontologii (OWL)
          </button>
        </nav>
      </header>

      {error && <div className="alert error">Błąd: {error}</div>}

      {/* WIDOK 1: LISTA SYSTEMÓW I WYNIK ANALIZY */}
      {activeTab === "systems" && (
        <div className="grid">
          <section className="card">
            <h2>Zarejestrowane systemy AI</h2>
            {loading && <p>Ładowanie...</p>}
            {!loading && systems.length === 0 && (
              <p className="muted">
                Brak systemów. Dodaj pierwszy system AI, aby rozpocząć ocenę.
              </p>
            )}
            <div className="list">
              {systems.map((sys) => (
                <div key={sys.id} className="list-item">
                  <div>
                    <strong>{sys.name}</strong>
                    <div className="meta">
                      Obszar: <span>{sys.domainArea}</span> | Dane:{" "}
                      <span>{sys.dataType}</span>
                    </div>
                    {sys.description && (
                      <p className="desc">{sys.description}</p>
                    )}
                  </div>
                  <div className="actions">
                    <button
                      className="btn-primary"
                      onClick={() => handleAnalyze(sys.id)}
                    >
                      Analizuj
                    </button>
                    <button
                      className="btn-danger"
                      onClick={() => handleDelete(sys.id)}
                    >
                      Usuń
                    </button>
                  </div>
                </div>
              ))}
            </div>
          </section>

          <section className="card">
            <h2>Wynik ostatniej analizy</h2>
            {!selectedResult ? (
              <p className="muted">
                Kliknij „Analizuj” przy wybranym systemie, aby zobaczyć
                wymagania prawne.
              </p>
            ) : (
              <div className="result-box">
                <h3>{selectedResult.aiSystemName}</h3>
                <div
                  className={`badge ${selectedResult.riskCategory.toLowerCase()}`}
                >
                  Kategoria ryzyka: {selectedResult.riskCategory}
                </div>
                <h4>Zidentyfikowane obowiązki i wymagania:</h4>
                <ul className="obligations-list">
                  {selectedResult.obligations.map((ob, idx) => (
                    <li key={idx}>{ob}</li>
                  ))}
                </ul>
                <p className="disclaimer">
                  * Wynik ma charakter informacyjny i nie stanowi formalnej
                  porady prawnej.
                </p>
              </div>
            )}
          </section>
        </div>
      )}

      {/* WIDOK 2: FORMULARZ DODAWANIA SYSTEMU */}
      {activeTab === "create" && (
        <section className="card form-card">
          <h2>Dodaj nowy system AI do oceny</h2>
          <form onSubmit={handleCreateSubmit} className="form">
            <label>
              Nazwa systemu AI *
              <input
                type="text"
                required
                placeholder="np. System preselekcji CV"
                value={form.name}
                onChange={(e) => setForm({ ...form, name: e.target.value })}
              />
            </label>

            <label>
              Obszar zastosowania (Domain Area)
              <select
                value={form.domainArea}
                onChange={(e) =>
                  setForm({ ...form, domainArea: e.target.value })
                }
              >
                <option value="HR / Rekrutacja">
                  HR / Rekrutacja (High Risk)
                </option>
                <option value="Medycyna / Zdrowie">
                  Medycyna / Zdrowie (High Risk)
                </option>
                <option value="Social Scoring">
                  Social Scoring (Unacceptable Risk)
                </option>
                <option value="Chatbot / Obsługa klienta">
                  Chatbot / Generowanie treści (Limited Risk)
                </option>
                <option value="Optymalizacja procesów / Logistyka">
                  Optymalizacja procesów (Minimal Risk)
                </option>
              </select>
            </label>

            <label>
              Typ przetwarzanych danych (Data Type)
              <select
                value={form.dataType}
                onChange={(e) => setForm({ ...form, dataType: e.target.value })}
              >
                <option value="PersonalData">
                  Dane osobowe (PersonalData)
                </option>
                <option value="BiometricData">
                  Dane biometryczne (BiometricData)
                </option>
                <option value="NonPersonalData">
                  Dane nieosobowe / techniczne (NonPersonalData)
                </option>
              </select>
            </label>

            <label>
              Opis działania i przeznaczenia
              <textarea
                rows={3}
                placeholder="Krótki opis tego, jak działa model i jakie decyzje wspiera..."
                value={form.description}
                onChange={(e) =>
                  setForm({ ...form, description: e.target.value })
                }
              />
            </label>

            <button type="submit" className="btn-primary" disabled={loading}>
              {loading
                ? "Zapisywanie i analizowanie..."
                : "Zapisz i uruchom analizę zgodności"}
            </button>
          </form>
        </section>
      )}

      {/* WIDOK 3: PRZEGLĄDARKA ONTOLOGII OWL */}
      {activeTab === "ontology" && (
        <div className="grid">
          <section className="card">
            <h2>Klasy w ontologii ({classes.length})</h2>
            <ul className="onto-list">
              {classes.map((c) => (
                <li key={c.uri}>
                  <strong>{c.name}</strong>
                  <span className="uri">{c.uri}</span>
                  {c.description && <p>{c.description}</p>}
                </li>
              ))}
            </ul>
          </section>

          <section className="card">
            <h2>Właściwości i relacje ({properties.length})</h2>
            <ul className="onto-list">
              {properties.map((p) => (
                <li key={p.uri}>
                  <strong>{p.name}</strong>
                  <span className="uri">{p.uri}</span>
                  {p.description && <p>{p.description}</p>}
                </li>
              ))}
            </ul>
          </section>
        </div>
      )}
    </div>
  );
}

export default App;
