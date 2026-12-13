using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlayerTrackerPlus
{
    // not using TrailRenderer, it rebuilds every point each frame and these never fade
    public class PlayerTrail : MonoBehaviour
    {
        const float Radius = 0.03f;
        const float Spacing = 0.2f;
        const float TeleportDistance = 3f;
        const int Sides = 3;
        const int MaxVerts = 256 * Sides;

        List<Mesh> meshes = new List<Mesh>();
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        Material mat;
        Mesh mesh;
        Quaternion rot = Quaternion.identity;
        Vector3 lastPoint;
        Vector3 lastPos;
        bool started;

        void Awake()
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        }

        void OnDestroy()
        {
            Destroy(mat);
            foreach (var m in meshes)
                Destroy(m);
        }

        public void Follow(Vector3 pos, Color color)
        {
            if (mat.color != color)
                mat.color = color;

            // start a new line after a teleport
            if (!started || Vector3.Distance(pos, lastPos) > TeleportDistance)
            {
                started = true;
                mesh = null;
                lastPoint = pos;
            }
            lastPos = pos;

            if (Vector3.Distance(pos, lastPoint) < Spacing) return;

            AddSegment(lastPoint, pos);
            lastPoint = pos;
        }

        void AddSegment(Vector3 from, Vector3 to)
        {
            // rotate from the last ring so the tube doesn't twist
            rot = (Quaternion.FromToRotation(rot * Vector3.forward, to - from) * rot).normalized;

            if (mesh == null || verts.Count >= MaxVerts)
            {
                NewMesh();
                AddRing(from);
            }

            int a = verts.Count - Sides;
            int b = verts.Count;
            AddRing(to);

            for (int i = 0; i < Sides; i++)
            {
                int next = (i + 1) % Sides;
                tris.Add(a + i);
                tris.Add(a + next);
                tris.Add(b + i);

                tris.Add(a + next);
                tris.Add(b + next);
                tris.Add(b + i);
            }

            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
        }

        void AddRing(Vector3 center)
        {
            for (int i = 0; i < Sides; i++)
                verts.Add(center + rot * Quaternion.Euler(0, 0, i * 360f / Sides) * Vector3.up * Radius);
        }

        void NewMesh()
        {
            verts.Clear();
            tris.Clear();

            mesh = new Mesh();
            mesh.MarkDynamic();
            meshes.Add(mesh);

            var obj = new GameObject("Part");
            obj.transform.SetParent(transform, false);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;

            var rend = obj.AddComponent<MeshRenderer>();
            rend.sharedMaterial = mat;
            rend.shadowCastingMode = ShadowCastingMode.Off;
            rend.receiveShadows = false;
        }
    }
}
