## 1. Întrebarea

10. Ce prag de scor separă întrebările cu și fără răspuns? (Măsura: precizie și recall pe regulamentul bibliotecii și toate cele 40 de întrebări din `eval_regulament.json`)

## 2. Rezultate

Rezultatele obținute pe setul de evaluare (`eval_regulament.json`, 40 de întrebări: 30 cu răspuns în regulament, 10 fără răspuns):

C1 (prag = 0.55): Precision = 0.83 (83%), Recall = 0.97 (97%) [TP=29, FP=6, FN=1]
C2 (prag = 0.65): Precision = 0.94 (94%), Recall = 0.90 (90%) [TP=27, FP=2, FN=3]
C3 (prag = 0.75): Precision = 0.96 (96%), Recall = 0.73 (73%) [TP=22, FP=1, FN=8]

|Configurația|Rezultate|
|-|-|
|C1 (prag = 0.55 — referință)|Precision = 0.83 (83%), Recall = 0.97 (97%)|
|C2 (prag = 0.65 — ales)|Precision = 0.94 (94%), Recall = 0.90 (90%)|
|C3 (prag = 0.75 — ales)|Precision = 0.96 (96%), Recall = 0.73 (73%)|

## 3. Concluzia și implementarea

* Configurația aleasă: C2 (prag de scor = 0.65) · de ce: La pragul inițial C1 (0.55), recall-ul este foarte mare (97%), dar modelul acceptă prea multe întrebări fără răspuns în regulament (6 fals pozitive, precision 83%), ceea ce crește riscul de răspunsuri greșite. La pragul foarte strict C3 (0.75), precision-ul crește la 96%, dar se pierd prea multe întrebări valide formulate diferit față de textul regulamentului (recall-ul scade la 73%). Pragul C2 (0.65) oferă cel mai bun echilibru între precizie (94%) și acoperire (90%), blocând întrebările irelevante fără a respinge întrebările valide.
* Unde este implementată în aplicație: Endpoint-ul API `POST /api/ask` în `Biblioteca/Controllers/AskApiController.cs` (folosind constanta `WinningThreshold = 0.65` și serviciul `DocumentIndex` din `Biblioteca/Rag/DocumentIndex.cs`), precum și evaluarea automată pe cele 3 praguri în `Biblioteca.Agent/Program.cs` (`EvaluarePraguri`).

## 4. Folosirea AI

* Instrumente folosite: Gemini
* La ce pași: Structurarea codului pentru calculul metricilor Precision și Recall pe cele 3 praguri (`EvaluarePraguri`), implementarea endpoint-ului `AskApiController` (`/api/ask`) și redactarea raportului `RAPORT.md`.