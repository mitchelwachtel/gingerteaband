#!/usr/bin/env bash
set -e
curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet"
"$HOME/.dotnet/dotnet" publish GingerTea.csproj -c Release -o publish