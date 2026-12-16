# Especificação: anchor-unity-package

Esta especificação descreve o comportamento do pacote na versão 0.4.0. Se o código e este texto divergirem, o código vale e o texto deve ser corrigido.

## 1. Anchor e ID

- Um anchor é identificado por um ID de texto.
- Um ID não pode ser vazio nem conter apenas espaços. `AnchorNode` lança `ArgumentException` nesse caso.
- A comparação de IDs diferencia maiúsculas de minúsculas (ordinal).
- O registro aceita o texto do ID como recebido: `"Hero_L_Hand "` e `"Hero_L_Hand"` são IDs diferentes. A varredura da janela recusa IDs com espaços nas bordas e registra um aviso (D-08).
- Caminho (`Path`): texto livre. `null` vira `""`.
- `Meta`: dicionário de texto no nó. Nenhuma parte do pacote o preenche hoje.

## 2. Lado e papel

- O ID é dividido em tokens pelo caractere `_`.
- `AnchorSide.Of(id)`: retorna `L` ou `R` se algum token for `L` ou `R`, sem diferenciar maiúsculas. Nos demais casos retorna `C`, inclusive para ID vazio ou `null`. Se houver `L` e `R`, vale o primeiro na ordem do ID.
  - Exemplos: `Hero_L_Hand` → `L`; `Lower` → `C`; `Body_R_Hand` → `R`.
- `AnchorQuery.RoleOf(id)`: retorna o texto após o último `_`. Se não houver `_`, retorna o ID inteiro. ID vazio ou `null` retorna `""`.
  - Exemplo: `Hero_L_Hand` → `Hand`.

## 3. Registro

- Guarda no máximo um nó por ID.
- `TryAdd(node)`: adiciona se o ID não existir; retorna `false` se já existir.
- `Add(node)`: adiciona ou substitui o nó de mesmo ID.
- `TryGet(id, out node)`: retorna `false` se `id` for `null` ou não existir.
- `Remove(id)`: retorna `false` se `id` for `null` ou não existir.
- `Clear()`: remove todos os nós. `Count` informa a quantidade.
- `Search(query)`: retorna os nós que casam com a consulta, ordenados pelo ID (ordinal).
- `ReplaceAll(nodes)`: valida a coleção inteira antes de trocar o conteúdo. Se houver nó `null` ou ID repetido, lança `ArgumentException` e o registro não muda. Se a coleção for `null`, lança `ArgumentNullException`.

## 4. Busca

- Consulta vazia ou `null` casa com todos os nós.
- Caso contrário, casa se a consulta aparecer como trecho do ID ou do caminho, sem diferenciar maiúsculas de minúsculas.

## 5. Validação

- `AnchorValidate.Missing(registro, ids...)`: retorna, na mesma ordem, os IDs que não estão no registro.

## 6. Componente AnchorTag

- Campo `anchorId` (texto). `null` vira `""`.
- Um componente por GameObject (`DisallowMultipleComponent`). Menu: `Anchor/Anchor Tag`.

## 7. Varredura da janela (editor)

- Coleta os `AnchorTag` com `Resources.FindObjectsOfTypeAll`.
- Ignora assets (objetos persistentes) e objetos que não estão em cena válida.
- ID vazio ou só com espaços: registra o aviso "Empty ID" e não adiciona ao registro.
- Ordem: os candidatos são ordenados pelo caminho (ordinal) antes da varredura, então a escolha é determinística.
- ID repetido: registra o aviso "Duplicate ID". Vale o primeiro na ordem acima.
- ID com espaços nas bordas: registra o aviso "ID with surrounding spaces" e não entra no registro.
- Caminho exibido: `<caminho da cena>:<pais>/<nome>`.
- Disparo: a cada mudança na hierarquia, com atraso de 0,5 s (debounce) e teto de 2 s, e pelo botão "Scan loaded scenes".
- A lista de busca é recalculada só quando o texto muda ou quando a varredura roda.

## 8. Testes

- `HostTests`: checks de domínio, executados com `dotnet run`, sem Unity.
- `Tests/Editor`: testes NUnit EditMode, executados pelo Unity Test Runner.

## Apêndice: tabela h64

A tabela abaixo veio sem legenda no arquivo original. Não identificamos sua origem nem sua função, então ela foi mantida sem alteração. Decisão pendente.

| i | h64 |
|---|-----|
| 0 | 8337998813f810cd |
| 1 | 5e6433a93eb8ee0c |
| 2 | 9d6d32f50ea5a03f |
| 3 | b2ead30def1ea9d6 |
| 4 | 0a630c4f95fa33d1 |
| 5 | 3d5fd17e4b07c030 |
| 6 | 1b8f2f464c601743 |
| 7 | 112478b04e3e826a |
| 8 | b47e3deb58648be5 |
| 9 | 5a0f14868380c904 |
| 10 | b13e2662b38a9774 |
| 11 | 16e8d9b1140ffa55 |
| 12 | 527d5a018374815e |
| 13 | ad553eb5182a9ac7 |
| 14 | 094ab044f89a6898 |
| 15 | 501ebf72faca02b9 |
| 16 | fffd95b39c853412 |
| 17 | 26d412550b891b6b |
| 18 | 0c372d633a646bfc |
| 19 | f1a341a167e3d2bd |
| 20 | 6d9210210dba824d |
| 21 | 48beaa42387b5f8c |
| 22 | 87c7a98e086811bf |
| 23 | 9d4549a6e8e11b56 |
| 24 | f4bd82e88fbca551 |
| 25 | 27ba481744ca31b0 |
| 26 | 05e9a5df462288c3 |
| 27 | fb7eef494800f3ea |
| 28 | 9ed8b4845226fd65 |
| 29 | 44698b1f7d433a84 |
| 30 | d2718779577e923a |
| 31 | 881b3161f35acb93 |
| 32 | 13409c3cbf5a1c80 |
| 33 | 8b312b1119d3f521 |
| 34 | 9180d9c2f9fa5a26 |
| 35 | 1af99513b886030f |
| 36 | f16aebcb401643dc |
| 37 | 32314f5815bd5d1d |
| 38 | 9237f7165fb2f772 |
| 39 | 9e01eb080448e1cb |
| 40 | 4ae6a7837320c713 |
| 41 | 953cfd9ad7448dba |
| 42 | 4dfca1329999f0a1 |
| 43 | d60c125e3f201800 |
| 44 | ddc50b35384bfe8f |
| 45 | 544c4fe479c055a6 |
| 46 | f4fcc5799583589d |
| 47 | b43661ecbfdc3f5c |
| 48 | 60cd6129840edd4b |
| 49 | 55036d37df78f2f2 |
| 50 | 36127ff2c64d4f50 |
| 51 | c01a73c72ae56171 |
| 52 | 14ba73e150c6f48a |
| 53 | 271442da04d1e663 |
| 54 | 66420b82fe7ec02c |
| 55 | 2d5f9d06a5edbeed |
| 56 | 30c2aaedbb929f76 |
| 57 | e450f9f1ecd8975f |
| 58 | 0da1deb65d4938c8 |
| 59 | 8e855d05c5120ae9 |
| 60 | 4803832b7448e209 |
| 61 | 9d2dcf0e00f3dde8 |
| 62 | d114a2322f9e1fbb |
| 63 | 914ac97f9c93b362 |
| 64 | 3c3170a673dacca5 |
| 65 | e1c247419ef709c4 |
| 66 | 918fbc8406a86497 |
| 67 | c10d62311611e72e |
| 68 | 92163f0ab1707491 |
| 69 | c5130439667e00f0 |
| 70 | 6010bfc868a716d6 |
| 71 | 4a931faf882e0d3f |
| 72 | 0b8a2063b8415b0c |
| 73 | 305d86428d807dcd |
| 74 | be4a656ac7c6ef6a |
| 75 | c8b51c00c5e88443 |
| 76 | ea85be38c4902d30 |
| 77 | b788f90a0f82a0d1 |
| 78 | e6801c307424136e |
| 79 | b702768364ba90d7 |
| 80 | 0d5e95d107f408bf |
| 81 | 22dc35e9e86d1256 |
| 82 | f328fc640d46794d |
| 83 | ce5596853807568c |
| 84 | 8b80922245ae7fc3 |
| 85 | 8115db8c478ceaea |
| 86 | 7a546f2b8f489c51 |
| 87 | ad51345a445628b0 |
| 88 | 79cdeca4e4808c57 |
| 89 | a94b9251f3ea0eee |
| 90 | 7701d80e3fa23adc |
| 91 | b7c83b9b1549541d |
| 92 | 1717c605f9865126 |
| 93 | a0908156b811fa0f |
| 94 | 98d7887fbee61380 |
| 95 | 10c81754195fec21 |
| 96 | 580873bc570a893a |
| 97 | 0db21da4f2e6c293 |
| 98 | cc5e859aae7105d4 |
| 99 | 6e556bbe35f84835 |
| 100 | 5b59668bc7bb6c0c |
| 101 | 802ccc6a9cfa8ecd |
| 102 | afe005f0782127d6 |
| 103 | 9a6265d797a81e3f |
| 104 | 3a550460d40a3e30 |
| 105 | 07583f321efcb1d1 |
| 106 | 0e19ab92d741006a |
| 107 | 18846228d5629543 |
| 108 | 570447690c834704 |
| 109 | b17370cde16709e5 |
| 110 | 265cdbde5b0eadef |
| 111 | cc025062d0018406 |
| 112 | 66e541c8d5700ffd |
| 113 | 81792d8aa7f0a93c |
| 114 | 24376349e22d89f3 |
| 115 | bfb1e4b565ca339a |
| 116 | a77b83de6ec28181 |
| 117 | 0ab0026fa0cc4560 |
| 118 | 22973edc85b6d807 |
| 119 | c7bf5a28f100be9e |
