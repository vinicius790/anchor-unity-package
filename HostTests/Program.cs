using System;
using System.Collections.Generic;
using Anchor;
using Anchor.Editor;

class Program
{
    static int passed;

    static void Check(bool condition, string what)
    {
        if (!condition) throw new Exception("check failed: " + what);
        passed++;
    }

    static void Main()
    {
        // Registro
        var r = new AnchorRegistry();
        Check(r.TryAdd(new AnchorNode("B", "Body/Hand")), "TryAdd adiciona ID novo");
        Check(!r.TryAdd(new AnchorNode("B", "Other")), "TryAdd recusa duplicata");
        r.Add(new AnchorNode("A", "Root"));
        Check(r.Search("")[0].Id == "A", "busca vazia ordenada por ID");
        Check(r.Search("hand").Count == 1, "busca sem diferenciar maiusculas, pelo caminho");
        try
        {
            r.ReplaceAll(new[] { new AnchorNode("X", ""), new AnchorNode("X", "") });
            throw new Exception("ReplaceAll aceitou duplicata");
        }
        catch (ArgumentException) { passed++; }
        Check(r.Count == 2, "ReplaceAll e atomico: registro intacto apos falha");
        Check(r.Remove("A"), "Remove retorna true para ID existente");
        Check(!r.Remove(null), "Remove(null) retorna false");

        // Lado e papel
        Check(AnchorSide.Of("Lower") == "C", "lado: token Lower nao e L");
        Check(AnchorSide.Of("Body_R_Hand") == "R", "lado: token R");
        Check(AnchorSide.Of("Hero_L_Hand") == "L", "lado: token L");
        Check(AnchorSide.Of("Hero_l_Hand") == "L", "lado: sem diferenciar maiusculas");
        Check(AnchorSide.Of("Hero_L_R") == "L", "lado: primeiro token L/R vence");
        Check(AnchorSide.Of("") == "C" && AnchorSide.Of(null) == "C", "lado: vazio e nulo viram C");
        Check(AnchorQuery.RoleOf("Hero_L_Hand") == "Hand", "papel: ultimo token");
        Check(AnchorQuery.RoleOf("Hero") == "Hero", "papel: ID sem separador");
        Check(AnchorQuery.RoleOf("") == "" && AnchorQuery.RoleOf(null) == "", "papel: vazio e nulo");

        // Validacao (AnchorValidate.Missing)
        var reg = new AnchorRegistry();
        reg.Add(new AnchorNode("A", ""));
        var missing = AnchorValidate.Missing(reg, "A", "B", "C");
        Check(missing.Length == 2 && missing[0] == "B" && missing[1] == "C", "Missing devolve os ausentes na ordem recebida");
        Check(AnchorValidate.Missing(reg).Length == 0, "Missing sem IDs devolve vazio");

        // Varredura (AnchorScanner)
        var candidates = new List<AnchorCandidate<int>>
        {
            new AnchorCandidate<int>("X", "x", "Scene:X", 1),
            new AnchorCandidate<int>("", "vazio", "Scene:vazio", 2),
            new AnchorCandidate<int>(" Y", "espaco", "Scene:Y", 3),
            new AnchorCandidate<int>("X", "dup", "Scene:X2", 4),
            new AnchorCandidate<int>("Z", "z", "Scene:Z", 5),
        };
        var scan = AnchorScanner.Scan(candidates);
        Check(scan.Registry.Count == 2, "scanner: registra so IDs validos unicos");
        Check(scan.Targets["X"] == 1 && scan.Targets["Z"] == 5, "scanner: o primeiro candidato vence");
        Check(!scan.Targets.ContainsKey(" Y"), "scanner: ID com espaco nas bordas nao entra");
        Check(scan.Issues.Count == 3, "scanner: tres avisos");
        Check(scan.Issues.Contains("Empty ID: vazio"), "scanner: aviso de ID vazio");
        Check(scan.Issues.Contains("Duplicate ID: X"), "scanner: aviso de duplicata");
        Check(scan.Issues.Exists(s => s.StartsWith("ID with surrounding spaces")), "scanner: aviso de espaco nas bordas");
        Check(AnchorScanner.Scan(new List<AnchorCandidate<int>>()).Registry.Count == 0, "scanner: lista vazia");

        Console.WriteLine(passed + " anchor host checks passed");
    }
}
