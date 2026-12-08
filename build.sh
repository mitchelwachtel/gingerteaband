#!/usr/bin/env bash
set -e
curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet"
"$HOME/.dotnet/dotnet" publish GingerTea.csproj -c Release -o publish

# Bake the finished page into index.html so search engines and AI tools can read it.
# If this step fails, the site still deploys, just without the baked-in page.
"$HOME/.dotnet/dotnet" run --project Prerender/Prerender.csproj -c Release -- publish/wwwroot \
  || echo "Prerender skipped: the site was published without it."
