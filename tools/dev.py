#!/usr/bin/env python3
"""Comandos do pacote Anchor.

  build    compila o HostTests (dotnet build)
  test     roda os checks de domínio do HostTests (dotnet run)
  package  gera dist/anchor-unity-package-<versão>.zip; use --dry-run para só listar

Os testes EditMode da Unity não rodam aqui: use o Unity Test Runner.
"""
import argparse
import json
import subprocess
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
HOST = ROOT / "HostTests" / "Anchor.HostTests.csproj"
# Pastas geradas que nunca entram no pacote.
EXCLUDE = {".git", "bin", "obj", "dist", "build", "Library", "Temp"}


def run(args):
    try:
        subprocess.run(args, cwd=ROOT, check=True)
    except FileNotFoundError:
        sys.exit("dotnet não encontrado: instale o SDK do .NET 8.")
    except subprocess.CalledProcessError as error:
        sys.exit(error.returncode)


def version():
    with open(ROOT / "package.json", encoding="utf-8") as file:
        return json.load(file)["version"]


def package_files():
    for path in sorted(ROOT.rglob("*")):
        rel = path.relative_to(ROOT)
        if not path.is_file() or path.is_symlink():
            continue
        if EXCLUDE.intersection(rel.parts[:-1]):
            continue
        yield path, rel


def package(dry_run):
    name = f"anchor-unity-package-{version()}"
    files = list(package_files())
    if dry_run:
        for _, rel in files:
            print(rel.as_posix())
        print(f"{len(files)} arquivos para {name}.zip (dry-run, nada gravado)")
        return
    dist = ROOT / "dist"
    dist.mkdir(exist_ok=True)
    destination = dist / f"{name}.zip"
    with zipfile.ZipFile(destination, "w", zipfile.ZIP_DEFLATED) as out:
        for path, rel in files:
            out.write(path, Path(name) / rel)
    print(destination)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("command", choices=["build", "test", "package"])
    parser.add_argument("--dry-run", action="store_true", help="package: só lista os arquivos")
    args = parser.parse_args()
    if args.command == "build":
        run(["dotnet", "build", str(HOST)])
    elif args.command == "test":
        run(["dotnet", "run", "--project", str(HOST)])
    else:
        package(args.dry_run)


if __name__ == "__main__":
    main()
