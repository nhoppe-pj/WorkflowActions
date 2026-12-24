# WorkflowActions

## Continuous Integration

Projekt `MojaAplikacja` korzysta z .NET 10.0.x. Kontrole uruchamiają się przy `push` do `main`, przy `pull_request` do `main` oraz ręcznie przez `workflow_dispatch`.

- `build` przywraca zależności, kompiluje i uruchamia program.
- `format` sprawdza formatowanie programu i testów.
- `test` po udanym `build` uruchamia trzy testy xUnit.

Logi są w **Actions → Build .NET project** po wybraniu uruchomienia i zadania.
W sekcji **Artifacts** przez 7 dni są dostępne `app-<SHA>` i `wyniki-testow` z raportem TRX, który zapisuje się też po nieudanym teście.
