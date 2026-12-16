using System.Linq;
namespace Anchor.Editor
{
    public static class AnchorValidate
    {
        public static string[] Missing(Anchor.AnchorRegistry reg, params string[] ids)
        {
            return ids.Where(id => !reg.TryGet(id, out _)).ToArray();
        }
    }
}
