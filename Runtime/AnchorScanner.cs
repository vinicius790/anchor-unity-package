using System;
using System.Collections.Generic;

namespace Anchor
{
    // Um objeto candidato à varredura, já lido do editor. T é o tipo do alvo (ex.: GameObject).
    public sealed class AnchorCandidate<T>
    {
        public string Id { get; }
        public string Name { get; }
        public string Path { get; }
        public T Source { get; }

        public AnchorCandidate(string id, string name, string path, T source)
        {
            Id = id ?? "";
            Name = name ?? "";
            Path = path ?? "";
            Source = source;
        }
    }

    public sealed class AnchorScanResult<T>
    {
        public AnchorRegistry Registry { get; } = new AnchorRegistry();
        public Dictionary<string, T> Targets { get; } = new Dictionary<string, T>(StringComparer.Ordinal);
        public List<string> Issues { get; } = new List<string>();
    }

    public static class AnchorScanner
    {
        // A ordem dos candidatos decide quem vence em caso de ID repetido: o primeiro vence.
        public static AnchorScanResult<T> Scan<T>(IEnumerable<AnchorCandidate<T>> candidates)
        {
            if (candidates == null) throw new ArgumentNullException(nameof(candidates));

            var result = new AnchorScanResult<T>();
            foreach (var candidate in candidates)
            {
                if (string.IsNullOrWhiteSpace(candidate.Id))
                {
                    result.Issues.Add("Empty ID: " + candidate.Name);
                    continue;
                }
                if (candidate.Id != candidate.Id.Trim())
                {
                    result.Issues.Add("ID with surrounding spaces: '" + candidate.Id + "'");
                    continue;
                }
                if (!result.Registry.TryAdd(new AnchorNode(candidate.Id, candidate.Path)))
                {
                    result.Issues.Add("Duplicate ID: " + candidate.Id);
                    continue;
                }
                result.Targets.Add(candidate.Id, candidate.Source);
            }

            result.Issues.Sort(StringComparer.Ordinal);
            return result;
        }
    }
}
