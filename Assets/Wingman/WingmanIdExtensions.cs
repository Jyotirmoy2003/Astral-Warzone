using UnityEngine;

namespace WingmanInspector {
    /// <summary>
    /// Unity 6.5 made Object.GetInstanceID() a compile error. Wingman only needs a per-session
    /// int key to tell objects apart, so derive one from the object's EntityId.
    /// </summary>
    internal static class WingmanIdExtensions {
        public static int GetStableId(this Object obj) => obj.GetEntityId().GetHashCode();
    }
}
