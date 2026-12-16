using System;
namespace Anchor
{
    public static class AnchorSide
    {
        public static string Of(string id)
        {
            if (string.IsNullOrEmpty(id)) return "C";
            foreach (var token in id.Split('_'))
            {
                if (string.Equals(token, "L", StringComparison.OrdinalIgnoreCase)) return "L";
                if (string.Equals(token, "R", StringComparison.OrdinalIgnoreCase)) return "R";
            }
            return "C";
        }
    }
}
