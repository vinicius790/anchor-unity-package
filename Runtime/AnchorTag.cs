using UnityEngine;
namespace Anchor
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Anchor/Anchor Tag")]
    public sealed class AnchorTag : MonoBehaviour
    {
        [SerializeField] string anchorId = "";
        public string AnchorId { get => anchorId; set => anchorId = value ?? ""; }
    }
}
