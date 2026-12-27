#!/usr/bin/env bash
set -euo pipefail
output=$(printf 'admin\n1234\n1\n1\nAda Lovelace\n1000\n1\n1\n1\n2\n7\n8\n' | dotnet run --no-build)
grep -q 'Employee added successfully' <<< "$output"
grep -q 'Employee ID must be positive and unique' <<< "$output"
grep -q 'Ada Lovelace' <<< "$output"
grep -q 'Bonus:' <<< "$output"
grep -q 'Thank you' <<< "$output"
