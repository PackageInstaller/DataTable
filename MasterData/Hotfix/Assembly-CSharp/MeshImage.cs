using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class MeshImage : Image
{
	public Vector3 overridePostion;

	public Vector3 overrideRotation;

	public Vector3 overrideScale = new Vector3(100f, 100f, 100f);

	public Mesh mesh;

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		if (mesh != null)
		{
			IMKMEEMFBJP.Clear();
			int[] triangles = mesh.triangles;
			Vector3[] vertices = mesh.vertices;
			Vector3[] normals = mesh.normals;
			Vector2[] uv = mesh.uv;
			Matrix4x4 identity = Matrix4x4.identity;
			identity.m00 = overrideScale.x;
			identity.m11 = overrideScale.y;
			identity.m22 = overrideScale.z;
			for (int i = 0; i < vertices.Length; i++)
			{
				IMKMEEMFBJP.AddVert(new UIVertex
				{
					position = identity.MultiplyPoint3x4(Quaternion.Euler(overrideRotation) * vertices[i] + overridePostion),
					uv0 = uv[i],
					normal = normals[i],
					color = color
				});
			}
			for (int j = 0; j < triangles.Length; j += 3)
			{
				IMKMEEMFBJP.AddTriangle(triangles[j], triangles[j + 1], triangles[j + 2]);
			}
		}
	}
}
