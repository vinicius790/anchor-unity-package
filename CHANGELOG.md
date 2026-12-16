# Changelog

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/).

## [0.4.0] — 2026-12-15

### Adicionado
- Tipos públicos `AnchorScanner`, `AnchorCandidate<T>` e `AnchorScanResult<T>` (Runtime), usados pela janela.

### Alterado
- A lógica de varredura da janela foi movida para `AnchorScanner` (Runtime), testável sem Unity.
- A janela atualiza com atraso de 0,5 s ao mudar a hierarquia, com teto de 2 s, e recalcula a busca só quando o texto ou a varredura mudam (D-07).
- A varredura recusa IDs com espaços nas bordas, com aviso (D-08).
- Em caso de ID repetido, a escolha é determinística: vale o primeiro pelo caminho.
- Testes no HostTests para `AnchorQuery.RoleOf`, `AnchorValidate.Missing` e o scanner (D-09).
- Testes EditMode do scanner em `Tests/Editor/ScannerTests.cs`; o asmdef de testes passou a referenciar `Anchor.Editor`.
- `tools/dev.py` simplificado: ramos de Cargo, Go, CMake, Godot e pyproject removidos; `build` e `test` separados; o zip sai como `dist/anchor-unity-package-<versão>.zip`; `package --dry-run` lista os arquivos sem gravar nada (D-10, D-11).

### Corrigido
- A janela recalcula a lista só no Layout do IMGUI, e a varredura do botão passa pelo update, não pelo OnGUI.
- O asmdef do HostTests passou a referenciar `Anchor.Editor`.

### Pendências
- Esta versão ainda não foi validada: o HostTests e os testes EditMode estão pendentes (ver `PLANO_DESENVOLVIMENTO.md`, Anexo D).

## [0.3.0] — data não registrada

Versão atual de `package.json`. O histórico de versões anteriores não está neste repositório. O CHANGELOG anterior descrevia outro pacote e foi substituído.

### Incluído
- Runtime: `AnchorNode` (ID obrigatório, caminho e metadados), `AnchorRegistry` (`TryAdd`, `Add`, `TryGet`, `Remove`, `Clear`, `Search` com ordenação ordinal e `ReplaceAll` atômico), `AnchorSide` (lado `L`/`R`/`C` por tokens separados por `_`), `AnchorQuery` (`RoleOf`) e o componente `AnchorTag`.
- Editor: janela **Window → Anchor → Scene Registry**, que varre as tags das cenas carregadas e lista IDs vazios e duplicados. `AnchorValidate.Missing`.
- Testes EditMode em `Tests/Editor/RegistryTests.cs` (2 testes NUnit).
- Testes de domínio fora do Unity em `HostTests/` (console .NET 8, 8 checks, executado com `dotnet run`).
- `tools/dev.py` com os comandos `test`, `build` e `package`.

### Pendências conhecidas
- A varredura da janela roda a cada mudança na hierarquia (D-07).
- IDs com espaços nas bordas não são normalizados (D-08).
- `AnchorQuery.RoleOf` e `AnchorValidate.Missing` não têm testes (D-09).
- `tools/dev.py` tem ramos que não se aplicam a este pacote (D-10).
