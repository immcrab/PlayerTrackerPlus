using UnityEngine;

namespace PlayerTrackerPlus
{
    public sealed class MonkeTrail : MonoBehaviour
    {
        private const float RingSpacing = 0.2f;
        private const float TeleportDistance = 3f;

        private Material material;
        private TubeSection section;
        private Quaternion heading = Quaternion.identity;
        private Vector3? lastPosition;
        private Vector3 lastRing;

        public static MonkeTrail Create(Transform parent)
        {
            var trail = new GameObject("Monke Trail").AddComponent<MonkeTrail>();
            trail.transform.SetParent(parent, false);
            return trail;
        }

        private void Awake() => material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));

        private void OnDestroy() => Destroy(material);

        public void Paint(Color color)
        {
            if (material.color != color)
                material.color = color;
        }

        public void Advance(Vector3 position)
        {
            if (HasTeleported(position))
            {
                section = null;
                lastRing = position;
            }

            lastPosition = position;

            if (Vector3.Distance(lastRing, position) >= RingSpacing)
                ExtendTo(position);
        }

        private bool HasTeleported(Vector3 position) =>
            lastPosition == null || Vector3.Distance(lastPosition.Value, position) > TeleportDistance;

        private void ExtendTo(Vector3 position)
        {
            Quaternion turn = Quaternion.FromToRotation(heading * Vector3.forward, position - lastRing);
            heading = (turn * heading).normalized;

            if (section == null || section.IsFull)
            {
                section = TubeSection.Create(transform, material);
                section.AddRing(lastRing, heading);
            }

            section.AddRing(position, heading);
            lastRing = position;
        }
    }
}
