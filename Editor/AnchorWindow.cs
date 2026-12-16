using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Anchor.Editor
{
    public sealed class AnchorWindow : EditorWindow
    {
        const double DebounceSeconds = 0.5;
        const double MaxDelaySeconds = 2.0;

        AnchorScanResult<GameObject> result = new AnchorScanResult<GameObject>();
        readonly List<AnchorNode> visible = new List<AnchorNode>();
        string query = "";
        string viewedQuery;
        Vector2 scroll;
        bool scanPending;
        bool scanRequested;
        double scanAt;
        double firstPendingAt;

        [MenuItem("Window/Anchor/Scene Registry")]
        static void Open() => GetWindow<AnchorWindow>("Anchors");

        void OnEnable()
        {
            EditorApplication.hierarchyChanged += MarkScanPending;
            EditorApplication.update += Tick;
            Scan();
        }

        void OnDisable()
        {
            EditorApplication.hierarchyChanged -= MarkScanPending;
            EditorApplication.update -= Tick;
        }

        // Mudanças de hierarquia chegam em rajadas; a varredura roda uma vez, depois do atraso.
        void MarkScanPending()
        {
            var now = EditorApplication.timeSinceStartup;
            if (!scanPending) firstPendingAt = now;
            scanPending = true;
            scanAt = now + DebounceSeconds;
            // Com mudanças contínuas, a varredura roda no máximo MaxDelaySeconds após a primeira.
            if (scanAt > firstPendingAt + MaxDelaySeconds) scanAt = firstPendingAt + MaxDelaySeconds;
        }

        void Tick()
        {
            if (scanRequested || (scanPending && EditorApplication.timeSinceStartup >= scanAt))
            {
                scanRequested = false;
                scanPending = false;
                Scan();
            }
        }

        void Scan()
        {
            var candidates = new List<AnchorCandidate<GameObject>>();
            foreach (var tag in Resources.FindObjectsOfTypeAll<AnchorTag>())
            {
                if (EditorUtility.IsPersistent(tag) || !tag.gameObject.scene.IsValid()) continue;
                candidates.Add(new AnchorCandidate<GameObject>(tag.AnchorId, tag.name, ScenePath(tag.transform), tag.gameObject));
            }
            // Ordenar pelo caminho torna determinística a escolha em caso de ID repetido.
            candidates.Sort((a, b) => string.CompareOrdinal(a.Path, b.Path));

            result = AnchorScanner.Scan(candidates);
            viewedQuery = null;
            Repaint();
        }

        static string ScenePath(Transform transform)
        {
            var path = transform.name;
            for (var parent = transform.parent; parent != null; parent = parent.parent)
                path = parent.name + "/" + path;
            return transform.gameObject.scene.path + ":" + path;
        }

        void OnGUI()
        {
            query = EditorGUILayout.TextField("Search", query);
            // O clique só pede a varredura; quem varre é o Tick, fora do OnGUI.
            if (GUILayout.Button("Scan loaded scenes")) scanRequested = true;

            // Só o Layout recalcula a lista: mudar a quantidade de controles fora dele quebra o IMGUI.
            if (Event.current.type == EventType.Layout && query != viewedQuery)
            {
                viewedQuery = query;
                visible.Clear();
                visible.AddRange(result.Registry.Search(query));
            }

            EditorGUILayout.LabelField(result.Registry.Count + " anchors; " + result.Issues.Count + " issues");
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var issue in result.Issues) EditorGUILayout.HelpBox(issue, MessageType.Warning);
            foreach (var node in visible)
            {
                if (GUILayout.Button(node.Id + " — " + node.Path))
                {
                    var target = result.Targets[node.Id];
                    Selection.activeGameObject = target;
                    EditorGUIUtility.PingObject(target);
                }
            }
            EditorGUILayout.EndScrollView();
        }
    }
}
