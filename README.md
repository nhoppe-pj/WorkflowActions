# WorkflowActions

`MojaAplikacja` to program konsolowy w C# dla .NET 10. Imię podaje się jako pierwszy
argument. Funkcja `UtworzPowitanie` usuwa spacje na brzegach i zostawia jedną spację
między imionami. Gdy imienia brakuje lub zawiera ono tylko białe znaki, program
wypisuje `Witaj, świecie!`.

## Uruchomienie lokalne

Zainstaluj .NET SDK 10.0.x i wykonaj polecenia w głównym katalogu repozytorium.

```sh
dotnet run --project src/MojaAplikacja/MojaAplikacja.csproj -- "Anna   Maria"
```

Wynik to `Witaj, Anna Maria!`. Cudzysłów pozwala przekazać oba imiona jako jeden argument.

### Formatowanie i testy

```sh
dotnet format --verify-no-changes
dotnet test tests/MojaAplikacja.Testy/MojaAplikacja.Testy.csproj --configuration Release --logger "trx;LogFileName=wyniki-testow.trx" --results-directory ./TestResults
```

Pierwsze polecenie sprawdza formatowanie bez zmiany plików. Drugie uruchamia
[testy xUnit](tests/MojaAplikacja.Testy/TestyPowitania.cs) i zapisuje wyniki w
`TestResults/wyniki-testow.trx`. Testy obejmują brak imienia, pusty tekst, same
białe znaki, polskie litery, spacje na brzegach i kilka spacji między imionami.

## Continuous Integration

[Konfiguracja GitHub Actions](.github/workflows/build.yml) dotyczy projektu
`MojaAplikacja`. Każde zadanie działa na `ubuntu-latest` z .NET SDK `10.0.x`.

- `push` uruchamia kontrole po wysłaniu zmian do `main`.
- `pull_request` uruchamia je po otwarciu, ponownym otwarciu lub aktualizacji PR-a do `main`.
- `workflow_dispatch` pozwala uruchomić je ręcznie przez **Actions → Sprawdzanie projektu .NET → Run workflow**.

Jeśli podczas sprawdzania tej samej gałęzi lub tego samego PR-a wystartuje
kolejny przebieg, `concurrency` anuluje starszy.

| Zadanie | Kiedy startuje | Co sprawdza |
| --- | --- | --- |
| `build` | Od razu | Sprawdza strukturę repozytorium, przywraca zależności, kompiluje i uruchamia aplikację w trybie Release. Następnie przygotowuje pliki do publikacji. |
| `format` | Równolegle z `build` | Uruchamia `dotnet format --verify-no-changes` dla aplikacji i testów z `WorkflowActions.slnx`. Wymagane poprawki formatowania powodują błąd. |
| `test` | Po sukcesie `build` (`needs: build`) | Uruchamia testy xUnit z `MojaAplikacja.Testy.csproj` dla metody `Program.UtworzPowitanie` i zapisuje raport TRX. |

W zakładce [Actions → Sprawdzanie projektu .NET](https://github.com/nhoppe-pj/WorkflowActions/actions/workflows/build.yml)
wybierz uruchomienie, a następnie zadanie i krok, żeby zobaczyć logi.
Krok **Uruchomienie testów xUnit** pokazuje wynik każdego przypadku.
W sekcji **Artifacts** na stronie podsumowania uruchomienia można pobrać dwa artefakty.

| Artefakt | Zawartość | Czas przechowywania |
| --- | --- | --- |
| `aplikacja-<SHA>` | Pliki aplikacji z `artifacts/app` dla danego SHA | 7 dni |
| `wyniki-testow` | Raport `wyniki-testow.trx` z katalogu `TestResults` | 7 dni |

Krok wysyłający raport ma warunek `if: always()`, więc próbuje przesłać wyniki
również po nieudanym teście. Zadanie `test` zachowuje wtedy status błędu.
Jeśli `build` się nie powiedzie, zadanie `test`
nie ruszy i raport nie powstanie.

### Ochrona gałęzi main

Po pierwszym uruchomieniu wszystkich trzech zadań w PR-ze do `main` w regule
[`Protect main`](https://github.com/nhoppe-pj/WorkflowActions/rules/30043201)
należy wymagać statusów `build`, `format` i `test` z GitHub Actions.
Nazwy zadań w pliku `build.yml` muszą odpowiadać nazwom wymaganych kontroli.
