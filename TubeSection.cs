using UnityEngine;
using UnityEngine.Rendering;

namespace PlayerTrackerPlus
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class TubeSection : MonoBehaviour
    {
        private const float Radius = 0.03f;
        private const int Sides = 3;
        private const int MaxRings = 256;
        private const int IndicesPerLink = Sides * 6;

        private static readonly Vector3[] Profile = BuildProfile();
        private static readonly int[] Indices = BuildIndices();

        private readonly Vector3[] vertices = new Vector3[MaxRings * Sides];
        private Mesh mesh;
        private int ringCount;

        public bool IsFull => ringCount == MaxRings;

        public static TubeSection Create(Transform parent, Material material)
        {
            var section = new GameObject("Tube Section").AddComponent<TubeSection>();
            section.transform.SetParent(parent, false);
            section.GetComponent<MeshRenderer>().sharedMaterial = material;
            return section;
        }

        private void Awake()
        {
            mesh = new Mesh();
            mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = mesh;

            var meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
        }

        private void OnDestroy() => Destroy(mesh);

        public void AddRing(Vector3 center, Quaternion heading)
        {
            int firstVertex = ringCount * Sides;
            for (int side = 0; side < Sides; side++)
                vertices[firstVertex + side] = center + heading * Profile[side];

            ringCount++;
            mesh.SetVertices(vertices, 0, ringCount * Sides);
            mesh.SetTriangles(Indices, 0, (ringCount - 1) * IndicesPerLink, 0);
        }

        private static Vector3[] BuildProfile()
        {
            var profile = new Vector3[Sides];
            for (int side = 0; side < Sides; side++)
                profile[side] = Quaternion.Euler(0f, 0f, side * 360f / Sides) * Vector3.up * Radius;

            return profile;
        }

        private static int[] BuildIndices()
        {
            var indices = new int[(MaxRings - 1) * IndicesPerLink];
            int index = 0;

            for (int ring = 0; ring < MaxRings - 1; ring++)
            {
                int back = ring * Sides;
                int front = back + Sides;

                for (int side = 0; side < Sides; side++)
                {
                    int next = (side + 1) % Sides;

                    indices[index++] = back + side;
                    indices[index++] = back + next;
                    indices[index++] = front + side;

                    indices[index++] = back + next;
                    indices[index++] = front + next;
                    indices[index++] = front + side;
                }
            }

            return indices;
        }
    }
}
