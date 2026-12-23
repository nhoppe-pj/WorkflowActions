#!/usr/bin/env bash
set -euo pipefail

SCIEZKA_PROJEKTU="${1:-}"

echo "Podana ścieżka do projektu to $SCIEZKA_PROJEKTU"

if ! command -v dotnet >/dev/null 2>&1; then
  echo "Nie znaleziono zestawu .NET SDK. Sprawdź instalację i zmienną PATH."
  exit 1
fi

if [[ -z "$SCIEZKA_PROJEKTU" ]]; then
  echo "Podaj ścieżkę do projektu jako pierwszy argument."
  exit 1
fi

if [[ ! -f "$SCIEZKA_PROJEKTU" ]]; then
  echo "Nie znaleziono pliku projektu $SCIEZKA_PROJEKTU"
  exit 1
fi

if [[ ! -s "README.md" ]]; then
  echo "Brakuje pliku README.md lub plik jest pusty."
  exit 1
fi

echo "Struktura repozytorium jest poprawna."
