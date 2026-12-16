using System.Collections.Generic;
using Anchor;
using Anchor.Editor;
using NUnit.Framework;

namespace Anchor.Tests
{
    public class ScannerTests
    {
        [Test] public void FirstCandidateWinsOnDuplicateId()
        {
            var candidates = new List<AnchorCandidate<int>>
            {
                new AnchorCandidate<int>("X", "x", "Scene:A/X", 1),
                new AnchorCandidate<int>("X", "x2", "Scene:B/X", 2),
            };
            var result = AnchorScanner.Scan(candidates);
            Assert.AreEqual(1, result.Targets["X"]);
            CollectionAssert.Contains(result.Issues, "Duplicate ID: X");
        }

        [Test] public void EmptyAndSpacedIdsAreReportedAndNotRegistered()
        {
            var result = AnchorScanner.Scan(new List<AnchorCandidate<int>>
            {
                new AnchorCandidate<int>("", "vazio", "Scene:vazio", 1),
                new AnchorCandidate<int>(" Y", "espaco", "Scene:Y", 2),
            });
            Assert.AreEqual(0, result.Registry.Count);
            CollectionAssert.Contains(result.Issues, "Empty ID: vazio");
            Assert.IsTrue(result.Issues.Exists(s => s.StartsWith("ID with surrounding spaces")));
        }

        [Test] public void EmptyCandidateListGivesEmptyRegistry()
        {
            var result = AnchorScanner.Scan(new List<AnchorCandidate<int>>());
            Assert.AreEqual(0, result.Registry.Count);
            Assert.AreEqual(0, result.Issues.Count);
        }

        [Test] public void RoleOfUsesLastToken()
        {
            Assert.AreEqual("Hand", AnchorQuery.RoleOf("Hero_L_Hand"));
            Assert.AreEqual("Hero", AnchorQuery.RoleOf("Hero"));
            Assert.AreEqual("", AnchorQuery.RoleOf(""));
        }

        [Test] public void MissingKeepsRequestOrder()
        {
            var registry = new AnchorRegistry();
            registry.Add(new AnchorNode("A", ""));
            CollectionAssert.AreEqual(new[] { "B", "C" }, AnchorValidate.Missing(registry, "A", "B", "C"));
        }
    }
}
