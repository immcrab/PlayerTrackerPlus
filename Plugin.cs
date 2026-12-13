using BepInEx;
using UnityEngine;

namespace PlayerTrackerPlus
{
    [BepInPlugin("dev.playertrackerplus.gorillatag", "PlayerTracker+", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        void Awake()
        {
            // gtag can destroy the bepinex object, so use our own
            var obj = new GameObject("PlayerTracker+");
            obj.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(obj);
            obj.AddComponent<TrailManager>();
        }
    }
}
