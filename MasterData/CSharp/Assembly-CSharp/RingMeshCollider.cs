using System;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshCollider))]
public class RingMeshCollider : MonoBehaviour
{
	[Header("圆环半径（圆心到厚度中心的距离）")]
	[Min(0.01f)]
	public float radius = 5f;

	[Header("圆环的高度")]
	[Min(0.01f)]
	public float height = 3f;

	[Header("圆环的厚度")]
	[Min(0.01f)]
	public float width = 0.3f;

	[Header("网格精度")]
	[Range(8f, 32f)]
	public int segments = 32;

	[Header("无须顶面")]
	public bool noTop;

	[Header("无须底面")]
	public bool noBottom;

	[Header("碰撞设置")]
	public bool convex;

	public bool isTrigger;

	public PhysicMaterial physicMaterial;

	private Mesh _mesh;

	private void OnEnable()
	{
		Build();
	}

	private void OnValidate()
	{
		if (isActiveAndEnabled)
		{
			Build();
		}
	}

	private void OnDestroy()
	{
		if (_mesh != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(_mesh);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(_mesh);
			}
		}
	}

	[ContextMenu("Rebuild Ring Wall")]
	public void Build()
	{
		if (_mesh == null)
		{
			_mesh = new Mesh
			{
				name = "ProcRingWall",
				hideFlags = HideFlags.DontSave
			};
		}
		_mesh.Clear();
		float num = radius + width * 0.5f;
		float num2 = radius - width * 0.5f;
		int num3 = segments;
		int num4 = (num3 + 1) * 2;
		int num5 = ((!noTop) ? 1 : 0) + ((!noBottom) ? 1 : 0);
		int num6 = num4 * (2 + num5);
		int num7 = num3 * 2 * (2 + num5);
		Vector3[] array = new Vector3[num6];
		Vector3[] array2 = new Vector3[num6];
		int[] array3 = new int[num7 * 3];
		int num8 = 0;
		int ti = 0;
		int baseVert = num8;
		for (int i = 0; i <= num3; i++)
		{
			float f = (float)i / (float)num3 * MathF.PI * 2f;
			float num9 = Mathf.Cos(f);
			float num10 = Mathf.Sin(f);
			Vector3 vector = new Vector3(num9, 0f, num10);
			array[num8] = new Vector3(num9 * num, 0f, num10 * num);
			array2[num8] = vector;
			num8++;
			array[num8] = new Vector3(num9 * num, height, num10 * num);
			array2[num8] = vector;
			num8++;
		}
		BuildQuadStrip(ref ti, array3, baseVert, num3, flip: false);
		int baseVert2 = num8;
		for (int j = 0; j <= num3; j++)
		{
			float f2 = (float)j / (float)num3 * MathF.PI * 2f;
			float num11 = Mathf.Cos(f2);
			float num12 = Mathf.Sin(f2);
			Vector3 vector2 = new Vector3(0f - num11, 0f, 0f - num12);
			array[num8] = new Vector3(num11 * num2, 0f, num12 * num2);
			array2[num8] = vector2;
			num8++;
			array[num8] = new Vector3(num11 * num2, height, num12 * num2);
			array2[num8] = vector2;
			num8++;
		}
		BuildQuadStrip(ref ti, array3, baseVert2, num3, flip: true);
		if (!noTop)
		{
			int baseVert3 = num8;
			for (int k = 0; k <= num3; k++)
			{
				float f3 = (float)k / (float)num3 * MathF.PI * 2f;
				float num13 = Mathf.Cos(f3);
				float num14 = Mathf.Sin(f3);
				array[num8] = new Vector3(num13 * num2, height, num14 * num2);
				array2[num8] = Vector3.up;
				num8++;
				array[num8] = new Vector3(num13 * num, height, num14 * num);
				array2[num8] = Vector3.up;
				num8++;
			}
			BuildQuadStrip(ref ti, array3, baseVert3, num3, flip: true);
		}
		if (!noBottom)
		{
			int baseVert4 = num8;
			for (int l = 0; l <= num3; l++)
			{
				float f4 = (float)l / (float)num3 * MathF.PI * 2f;
				float num15 = Mathf.Cos(f4);
				float num16 = Mathf.Sin(f4);
				array[num8] = new Vector3(num15 * num, 0f, num16 * num);
				array2[num8] = Vector3.down;
				num8++;
				array[num8] = new Vector3(num15 * num2, 0f, num16 * num2);
				array2[num8] = Vector3.down;
				num8++;
			}
			BuildQuadStrip(ref ti, array3, baseVert4, num3, flip: true);
		}
		_mesh.vertices = array;
		_mesh.normals = array2;
		_mesh.triangles = array3;
		_mesh.RecalculateBounds();
		MeshCollider component = GetComponent<MeshCollider>();
		component.sharedMesh = null;
		component.sharedMesh = _mesh;
		component.convex = convex;
		component.isTrigger = convex && isTrigger;
		component.material = physicMaterial;
	}

	private void BuildQuadStrip(ref int ti, int[] tris, int baseVert, int seg, bool flip)
	{
		for (int i = 0; i < seg; i++)
		{
			int num = baseVert + i * 2;
			int num2 = num + 1;
			int num3 = num + 2;
			int num4 = num + 3;
			if (!flip)
			{
				tris[ti++] = num;
				tris[ti++] = num2;
				tris[ti++] = num3;
				tris[ti++] = num2;
				tris[ti++] = num4;
				tris[ti++] = num3;
			}
			else
			{
				tris[ti++] = num;
				tris[ti++] = num3;
				tris[ti++] = num2;
				tris[ti++] = num2;
				tris[ti++] = num3;
				tris[ti++] = num4;
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0f, 1f, 0.4f, 0.9f);
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = transform.localToWorldMatrix;
		float num = radius + width * 0.5f;
		float num2 = radius - width * 0.5f;
		DrawRing(num, 0f);
		DrawRing(num, height);
		DrawRing(num2, 0f);
		DrawRing(num2, height);
		Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
		for (int i = 0; i < 16; i++)
		{
			float f = (float)i / 16f * MathF.PI * 2f;
			float num3 = Mathf.Cos(f);
			float num4 = Mathf.Sin(f);
			Gizmos.DrawLine(new Vector3(num3 * num, 0f, num4 * num), new Vector3(num3 * num, height, num4 * num));
			Gizmos.DrawLine(new Vector3(num3 * num2, 0f, num4 * num2), new Vector3(num3 * num2, height, num4 * num2));
		}
		Gizmos.matrix = matrix;
	}

	private void DrawRing(float r, float y)
	{
		Vector3 vector = new Vector3(r, y, 0f);
		for (int i = 1; i <= 64; i++)
		{
			float f = (float)i / 64f * MathF.PI * 2f;
			Vector3 vector2 = new Vector3(Mathf.Cos(f) * r, y, Mathf.Sin(f) * r);
			Gizmos.DrawLine(vector, vector2);
			vector = vector2;
		}
	}
}
