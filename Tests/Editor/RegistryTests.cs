using System;
using NUnit.Framework;
namespace Anchor.Tests
{
    public class RegistryTests
    {
        [Test] public void ReplacementIsAtomic()
        {
            var registry = new AnchorRegistry(); registry.Add(new AnchorNode("old", "Root"));
            Assert.Throws<ArgumentException>(() => registry.ReplaceAll(new[]{ new AnchorNode("x",""), new AnchorNode("x","") }));
            Assert.IsTrue(registry.TryGet("old", out _));
        }
        [Test] public void SideUsesTokens()
        { Assert.AreEqual("C", AnchorSide.Of("Lower")); Assert.AreEqual("L", AnchorSide.Of("Hero_L_Hand")); }
    }
}
