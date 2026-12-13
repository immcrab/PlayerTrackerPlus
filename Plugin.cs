using BepInEx;
using UnityEngine;

namespace PlayerTrackerPlus
{
    [BepInPlugin(Guid, Name, Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Guid = "dev.playertrackerplus.gorillatag";
        private const string Name = "PlayerTracker+";
        private const string Version = "1.0.0";

        private void Awake()
        {
            var trailRoot = new GameObject(Name) { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(trailRoot);
            trailRoot.AddComponent<TrailManager>();
        }
    }
}
