using UnityEngine;

namespace DragonCinemaVR
{
    /// <summary>
    /// Assign the passthrough layer component provided by the installed Meta XR SDK.
    /// Kept SDK-version-agnostic so the project can compile before the optional SDK is imported.
    /// </summary>
    public class PassthroughAdapter : MonoBehaviour
    {
        [SerializeField] private Behaviour metaPassthroughLayer;
        [SerializeField] private GameObject setupNotice;

        void Start()
        {
            bool ready = metaPassthroughLayer != null;
            if (metaPassthroughLayer != null) metaPassthroughLayer.enabled = true;
            if (setupNotice != null) setupNotice.SetActive(!ready);
        }

        public void EnablePassthrough()
        {
            if (metaPassthroughLayer != null) metaPassthroughLayer.enabled = true;
        }

        public void DisablePassthrough()
        {
            if (metaPassthroughLayer != null) metaPassthroughLayer.enabled = false;
        }
    }
}
