using System;
using System.Collections.Generic;

namespace Anchor
{
    public sealed class AnchorNode
    {
        public string Id { get; }
        public string Path { get; }
        public Dictionary<string, string> Meta { get; } = new Dictionary<string, string>();
        public AnchorNode(string id, string path)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Anchor ID must not be empty", nameof(id));
            Id = id; Path = path ?? "";
        }
        public bool Matches(string query) => string.IsNullOrEmpty(query) ||
            Id.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
            Path.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    public sealed class AnchorRegistry
    {
        Dictionary<string, AnchorNode> _nodes = new Dictionary<string, AnchorNode>(StringComparer.Ordinal);
        public int Count => _nodes.Count;
        public void Add(AnchorNode node)
        {
            if (node == null) throw new ArgumentNullException(nameof(node));
            _nodes[node.Id] = node;
        }
        public bool TryAdd(AnchorNode node)
        {
            if (node == null) throw new ArgumentNullException(nameof(node));
            if (_nodes.ContainsKey(node.Id)) return false;
            _nodes.Add(node.Id, node); return true;
        }
        public bool TryGet(string id, out AnchorNode node)
        {
            node = null; return id != null && _nodes.TryGetValue(id, out node);
        }
        public bool Remove(string id) => id != null && _nodes.Remove(id);
        public void Clear() => _nodes.Clear();
        public List<AnchorNode> Search(string query)
        {
            var result = new List<AnchorNode>();
            foreach (var node in _nodes.Values) if (node.Matches(query)) result.Add(node);
            result.Sort((a, b) => StringComparer.Ordinal.Compare(a.Id, b.Id));
            return result;
        }
        // Validate the entire snapshot before replacing the current registry.
        public void ReplaceAll(IEnumerable<AnchorNode> nodes)
        {
            if (nodes == null) throw new ArgumentNullException(nameof(nodes));
            var staged = new Dictionary<string, AnchorNode>(StringComparer.Ordinal);
            foreach (var node in nodes)
            {
                if (node == null) throw new ArgumentException("Null anchor", nameof(nodes));
                if (staged.ContainsKey(node.Id)) throw new ArgumentException("Duplicate anchor: " + node.Id, nameof(nodes));
                staged.Add(node.Id, node);
            }
            _nodes = staged;
        }
    }
}
