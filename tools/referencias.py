#!/usr/bin/env python3
"""Gera docs/REFERENCIAS.md: catálogo de licenças dos zips de uma pasta.

Lê só o diretório central de cada zip e o arquivo de licença, em memória.
Não extrai nada e não grava nada além do catálogo.

Uso:  python tools/referencias.py "<pasta com os zips>"
"""
import os
import re
import sys
import zipfile
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "docs" / "REFERENCIAS.md"
DATA = "2026-12-15"

LICENSE_FILE = re.compile(r"^(LICEN[CS]E|COPYING|UNLICENSE)([._-].*)?$", re.IGNORECASE)
UNITY_MARK = re.compile(r"ProjectSettings/ProjectVersion\.txt$|\.meta$")
PKG_LICENSE = re.compile(r'"license"\s*:\s*"([^"]+)"')
NUMBERED = re.compile(r"^\d{2}-\d{2}-")

PERMISSIVE = {"MIT", "BSD-2-Clause", "BSD-3-Clause", "Apache-2.0", "ISC", "Zlib",
              "Unlicense", "CC0-1.0", "BSL-1.0"}
COPYLEFT_PREFIXES = ("GPL", "LGPL", "AGPL", "MPL", "EPL")
RESTRICTIVE = {"EULA Unity", "BUSL", "Proprietária", "UNLICENSED"}
# Permissivas ou livres, mas fora da lista permitida pela regra R-3.
FORA_R3 = {"CC-BY-4.0", "CC-BY-ND-4.0", "OpenMDW-1.1", "CERN-OHL-P-2.0", "Geant4", "CeCILL-B", "CeCILL"}
# Casos que o texto não resolve sozinho, lidos à mão. Chave: pasta/nome do zip.
OVERRIDES = {
    "Mega Metagross/Repositórios/poppy-simu-master": (
        "CC-BY-SA-4.0 (hardware) + GPL-3.0 (software)", "copyleft", "tabela de licenças do README"),
    "Mega Metagross/Repositórios/poppy-project.org-master": (
        "CC-BY-SA-4.0 (hardware) + GPL-3.0 (software)", "copyleft", "tabela de licenças do README"),
    "Jarvis/Repositórios/n8n-master": (
        "Sustainable Use License (n8n)", "restritiva", "licença própria com uso restrito"),
    "anchor-blender-addon/Repositórios/Blender-Full-Version-Desktop-main": (
        "sem licença", "sem licença", "LICENSE.MD é um README, sem texto de licença"),
}
CLASSES = ["permissiva", "copyleft", "fora de R-3", "restritiva", "sem licença",
             "nunca copiar", "não identificada", "erro de leitura"]


def detect(t):
    """Identifica a licença pelo texto. Devolve None se não reconhecer."""
    if re.search(r"GNU AFFERO", t, re.I):
        return "AGPL-3.0"
    if re.search(r"GNU LESSER|GNU LIBRARY", t, re.I):
        return "LGPL"
    if re.search(r"GNU GENERAL PUBLIC LICENSE", t, re.I):
        if re.search(r"Version 3", t, re.I):
            return "GPL-3.0"
        if re.search(r"Version 2", t, re.I):
            return "GPL-2.0"
        return "GPL"
    if re.search(r"Mozilla Public License", t, re.I):
        return "MPL-2.0"
    if re.search(r"Apache License", t, re.I) and re.search(r"Version 2\.0", t, re.I):
        return "Apache-2.0"
    if re.search(r"Boost Software License", t, re.I):
        return "BSL-1.0"
    if re.search(r"Eclipse Public License", t, re.I):
        return "EPL"
    if re.search(r"Business Source License", t, re.I):
        return "BUSL"
    if re.search(r"Unity Companion License|Unity Asset Store|Unity Terms of Service", t, re.I):
        return "EULA Unity"
    if re.search(r"Creative Commons Zero|CC0", t, re.I):
        return "CC0-1.0"
    if re.search(r"free and unencumbered software", t, re.I):
        return "Unlicense"
    cc = re.search(r"Attribution-NonCommercial-ShareAlike|Attribution-NonCommercial-NoDerivatives"
                   r"|Attribution-NonCommercial|Attribution-ShareAlike|Attribution-NoDerivatives"
                   r"|Attribution 4\.0 International|Creative Commons Attribution", t, re.I)
    if cc:
        nomes = {"attribution-noncommercial-sharealike": "CC-BY-NC-SA-4.0",
                 "attribution-noncommercial-noderivatives": "CC-BY-NC-ND-4.0",
                 "attribution-noncommercial": "CC-BY-NC-4.0",
                 "attribution-sharealike": "CC-BY-SA-4.0",
                 "attribution-noderivatives": "CC-BY-ND-4.0"}
        return nomes.get(cc.group(0).lower().replace(" ", "-"), "CC-BY-4.0")
    if re.search(r"CERN Open Hardware Licence", t, re.I):
        return "CERN-OHL-P-2.0"
    if re.search(r"Geant4 Software License", t, re.I):
        return "Geant4"
    if re.search(r"OpenMDW License Agreement", t, re.I):
        return "OpenMDW-1.1"
    if re.search(r"CeCILL", t, re.I):
        return "CeCILL-B" if re.search(r"CeCILL-B", t, re.I) else "CeCILL"
    if re.search(r"COMMUNITY LICENSE AGREEMENT", t, re.I):
        return "Licença comunitária G0.5"
    if re.search(r"MIT License|Permission is hereby granted, free of charge", t, re.I):
        return "MIT"
    if re.search(r"Permission to use, copy, modify, and/or distribute this software for any purpose with or without fee", t, re.I):
        return "ISC"
    if re.search(r"Altered source versions must be plainly marked", t, re.I):
        return "Zlib"
    if re.search(r"Redistribution and use in source and binary forms", t, re.I):
        return "BSD-3-Clause" if re.search(r"Neither the name", t, re.I) else "BSD-2-Clause"
    if re.search(r"All rights reserved", t, re.I):
        return "Proprietária"
    return None


def classe_de(lic):
    if lic is None:
        return "não identificada"
    if lic in PERMISSIVE:
        return "permissiva"
    if lic.startswith(COPYLEFT_PREFIXES) or lic.startswith("CC-BY-SA"):
        return "copyleft"
    if lic in FORA_R3:
        return "fora de R-3"
    if lic in RESTRICTIVE or lic.startswith(("CC-BY-NC", "Licença comunitária", "Sustainable Use")):
        return "restritiva"
    return "não identificada"


def inspect(path):
    """Lê um zip sem extrair. Devolve dicionário com a licença encontrada."""
    with zipfile.ZipFile(path) as zf:
        names = [n for n in zf.namelist() if not n.endswith("/")]
        unity = any(re.search(r"ProjectSettings/ProjectVersion\.txt$|\.meta$", n) for n in names)
        candidatos = [n for n in names if LICENSE_FILE.match(n.rsplit("/", 1)[-1])]
        if candidatos:
            alvo = min(candidatos, key=lambda n: (n.count("/"), n))
            texto = zf.open(alvo).read(6000).decode("utf-8", "replace")
            return {"lic": detect(texto), "fonte": alvo, "unity": unity,
                    "trecho": " ".join(texto.split())[:120], "arquivo": True}
        pacotes = [n for n in names if n.rsplit("/", 1)[-1] == "package.json"]
        if pacotes:
            alvo = min(pacotes, key=lambda n: (n.count("/"), n))
            texto = zf.open(alvo).read(20000).decode("utf-8", "replace")
            m = PKG_LICENSE.search(texto)
            if m:
                return {"lic": m.group(1), "fonte": alvo + " (campo license)", "unity": unity,
                        "trecho": "", "arquivo": False}
        return {"lic": None, "fonte": "", "unity": unity, "trecho": "", "arquivo": False}


def achar_zips(base, erros):
    for dirpath, _, files in os.walk(base, onerror=lambda e: erros.append(str(e))):
        for nome in files:
            if nome.lower().endswith(".zip"):
                yield Path(dirpath) / nome


def tema(pasta):
    return NUMBERED.sub("", pasta.split("/")[0]).replace("-", " ")


def uso(classe, pasta, unity):
    if classe == "permissiva":
        if unity:
            return "Referência de arquitetura Unity; cópia só na opção B, com aviso"
        return f"Referência de {tema(pasta)}; cópia só na opção B, com aviso"
    return {
        "copyleft": "Só leitura, como referência; não copiar (R-3)",
        "fora de R-3": "Só referência; fora da lista permitida (R-3), não copiar",
        "restritiva": "Fora de escopo: licença restritiva",
        "sem licença": "sem licença: não copiar",
        "nunca copiar": "Não copiar (R-3): código-fonte da Unity",
        "não identificada": "Ler a licença antes de decidir",
        "erro de leitura": "Verificar o zip",
    }[classe]


def celula(texto):
    return str(texto).replace("|", "\\|")


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) != 2:
        sys.exit('uso: python tools/referencias.py "<pasta com os zips>"')
    base = Path(sys.argv[1])
    erros_walk = []
    zips = list(achar_zips(base, erros_walk))

    linhas = []
    for z in zips:
        rel = z.relative_to(base)
        pasta = rel.parent.as_posix() if rel.parent.as_posix() != "." else "(raiz)"
        mb = z.stat().st_size / 1048576
        try:
            info = inspect(z)
        except (zipfile.BadZipFile, OSError, RuntimeError, ValueError, NotImplementedError) as e:
            linhas.append({"nome": z.stem, "pasta": pasta, "lic": "erro", "classe": "erro de leitura",
                           "mb": mb, "uso": uso("erro de leitura", pasta, False), "erro": str(e)})
            continue
        if "UnityCsReference" in z.name:
            classe = "nunca copiar"
        elif not info["arquivo"] and info["lic"] is None:
            classe = "sem licença"
        else:
            classe = classe_de(info["lic"])
        lic = info["lic"] if info["lic"] else ("sem licença" if classe == "sem licença" else "não reconhecida")
        chave = f"{pasta}/{z.stem}"
        if chave in OVERRIDES:
            lic, classe, _ = OVERRIDES[chave]
        linhas.append({"nome": z.stem, "pasta": pasta, "lic": lic, "classe": classe, "mb": mb,
                       "uso": uso(classe, pasta, info["unity"]), "unity": info["unity"],
                       "fonte": info["fonte"], "trecho": info["trecho"]})

    linhas.sort(key=lambda l: (l["pasta"].lower(), l["nome"].lower()))
    contagem = Counter(l["classe"] for l in linhas)
    total_mb = sum(l["mb"] for l in linhas)

    # Resumo no terminal, para conferência.
    print(f"zips encontrados: {len(zips)}; erros de varredura: {len(erros_walk)}")
    for e in erros_walk[:10]:
        print("  varredura:", e)
    print("classes:", dict(contagem))
    print("tamanho total MB: %.1f" % total_mb)
    print("--- não identificadas (trecho da licença) ---")
    for l in linhas:
        if l["classe"] in ("não identificada", "erro de leitura"):
            print(f"  {l['pasta']}/{l['nome']} | {l.get('fonte', '')} | {l.get('trecho', l.get('erro', ''))}")
    print("--- Unity (com licença) ---")
    for l in linhas:
        if l.get("unity"):
            print(f"  {l['pasta']}/{l['nome']} | {l['lic']} | {l['classe']}")

    cabecalho = [
        "# Catálogo de referências",
        "",
        f"Gerado por `tools/referencias.py` em {DATA} a partir de {len(zips)} zips "
        f"({total_mb:,.1f} MB). Não editar à mão: para atualizar, rode o script de novo.",
        "",
        "## Regras",
        "",
        "- **R-1 (opção A):** só catálogo. Nenhum arquivo deste catálogo é copiado para o pacote.",
        "- **R-3:** só licenças permissivas podem ser copiadas numa futura opção B, com entrada "
        "em `THIRD_PARTY_NOTICES.md`. Copyleft serve só como referência. Zip sem licença não é copiado. "
        "`UnityCsReference` nunca é copiado.",
        "- A licença é lida do arquivo de licença do zip, ou do campo `license` do `package.json`. "
        "Texto que o script não reconhece fica como *não identificada* até ser lido à mão.",
        "",
        "## Resumo por classe",
        "",
        "| Classe | Quantidade |",
        "|---|---:|",
    ]
    for c in CLASSES:
        if contagem.get(c):
            cabecalho.append(f"| {c} | {contagem[c]} |")
    cabecalho += [
        f"| **Total** | **{len(linhas)}** |",
        "",
        "## Repositórios",
        "",
        "| Repositório | Pasta | Licença | Classe | Tamanho | Uso sugerido |",
        "|---|---|---|---|---:|---|",
    ]
    corpo = [
        f"| {celula(l['nome'])} | {celula(l['pasta'])} | {celula(l['lic'])} | {l['classe']} | "
        f"{l['mb']:.2f} MB | {celula(l['uso'])} |"
        for l in linhas
    ]
    conteudo = "\n".join(cabecalho + corpo) + "\n"
    OUT.parent.mkdir(parents=True, exist_ok=True)
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write(conteudo)
    print(f"gravado: {OUT} ({len(linhas)} linhas)")


if __name__ == "__main__":
    main()
