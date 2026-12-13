using System.Collections.Generic;
using UnityEngine;

namespace PlayerTrackerPlus
{
    public class TrailManager : MonoBehaviour
    {
        Dictionary<VRRig, PlayerTrail> trails = new Dictionary<VRRig, PlayerTrail>();

        void OnEnable() => VRRigCache.OnRigDeactivated += OnRigLeft;
        void OnDisable() => VRRigCache.OnRigDeactivated -= OnRigLeft;

        void LateUpdate()
        {
            foreach (var rig in VRRigCache.ActiveRigs)
            {
                if (rig == null) continue;

                if (!trails.TryGetValue(rig, out var trail))
                {
                    trail = new GameObject("Trail").AddComponent<PlayerTrail>();
                    trail.transform.SetParent(transform, false);
                    trails[rig] = trail;
                }

                trail.Follow(rig.transform.position, rig.playerColor);
            }
        }

        // rigs get reused for the next person who joins
        void OnRigLeft(RigContainer container)
        {
            if (trails.Remove(container.Rig, out var trail))
                Destroy(trail.gameObject);
        }
    }
}
