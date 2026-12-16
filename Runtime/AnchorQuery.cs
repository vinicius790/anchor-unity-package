namespace Anchor {
    public static class AnchorQuery {
        public static string RoleOf(string id) {
            if (string.IsNullOrEmpty(id)) return "";
            var i = id.LastIndexOf('_');
            return i < 0 ? id : id.Substring(i + 1);
        }
    }
}
