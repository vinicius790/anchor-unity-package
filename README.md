# Anchor for Unity

Pacote UPM para Unity 2021.3+: componente `AnchorTag`, registro em memória,
busca e painel de seleção dos anchors das cenas carregadas.

No Package Manager, use **Add package from disk** e selecione `package.json`.
Adicione **Anchor Tag** a um GameObject e configure um ID estável, por exemplo
`Hero_L_Hand`. Abra **Window → Anchor → Scene Registry** para filtrar e selecionar
objetos; o painel mostra IDs vazios/duplicados e acompanha mudanças na hierarquia.

`AnchorRegistry` funciona sem UnityEngine: `TryAdd` recusa duplicatas, `Add`
substitui por ID, `Search` ordena deterministicamente e `ReplaceAll` valida todo
o snapshot antes de trocar o registro. IDs são sensíveis a maiúsculas; busca
não é. O lado usa tokens separados por `_`, evitando confundir `Lower` com `L`.

Execute os testes EditMode pelo Unity Test Runner ou os testes de domínio fora
do editor com `dotnet run --project HostTests/Anchor.HostTests.csproj`.
A lógica independente pode ser testada no .NET; a UI requer validação no editor
Unity. Não há exportador de cenas/FBX nem persistência automática do registro.

## Publicação como repositório

Esta pasta é a raiz do pacote: contém `package.json`, `Runtime/`, `Editor/` e `Tests/`. Para publicar no GitHub, use esta pasta como raiz do repositório. Os requisitos de integração estão nas seções acima.
