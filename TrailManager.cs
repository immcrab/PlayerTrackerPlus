using System.Collections.Generic;
using UnityEngine;

namespace PlayerTrackerPlus
{
    public sealed class TrailManager : MonoBehaviour
    {
        private readonly Dictionary<VRRig, MonkeTrail> trails = new Dictionary<VRRig, MonkeTrail>();

        private void OnEnable() => VRRigCache.OnRigDeactivated += EraseTrail;

        private void OnDisable() => VRRigCache.OnRigDeactivated -= EraseTrail;

        private void LateUpdate()
        {
            foreach (VRRig monke in VRRigCache.ActiveRigs)
            {
                if (monke == null)
                    continue;

                if (!trails.TryGetValue(monke, out MonkeTrail trail))
                {
                    trail = MonkeTrail.Create(transform);
                    trails.Add(monke, trail);
                }

                trail.Paint(monke.playerColor);
                trail.Advance(monke.transform.position);
            }
        }

        private void EraseTrail(RigContainer container)
        {
            if (trails.Remove(container.Rig, out MonkeTrail trail))
                Destroy(trail.gameObject);
        }
    }
}
