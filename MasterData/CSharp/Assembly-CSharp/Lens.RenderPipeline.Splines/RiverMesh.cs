using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline.Splines;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[AddComponentMenu("Spline/River Mesh", 101)]
public class RiverMesh : MonoBehaviour, ISplineChange
{
	[Serializable]
	public struct FoamSegmentData
	{
		public int index;

		public float value;
	}

	[SerializeField]
	private SplinePath spline;

	[SerializeField]
	private Material mat;

	public bool worldSpace = true;

	[Min(0f)]
	public float width = 1f;

	[Range(3f, 32f)]
	public int edges = 8;

	[Range(1f, 128f)]
	public int segments = 16;

	public float length = 1f;

	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve shapeCurve = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[NonReorderable]
	public List<FoamSegmentData> foamSegments;

	[NonReorderable]
	public List<int> foamEdges;

	[NonReorderable]
	public List<Vector2Int> foamDrops;

	private MeshFilter filter;

	private MeshRenderer render;

	[Range(0f, 2f)]
	public float gizmosSize;

	[SerializeField]
	public Mesh mesh;

	[SerializeField]
	[HideInInspector]
	private List<Vector3> vertex;

	[SerializeField]
	[HideInInspector]
	private List<int> triangles;

	[SerializeField]
	[HideInInspector]
	private List<Color> colors;

	[SerializeField]
	[HideInInspector]
	private List<Vector2> uvs;

	[SerializeField]
	[HideInInspector]
	private List<Vector3> normals;

	private void OnEnable()
	{
		if (filter == null)
		{
			filter = GetComponent<MeshFilter>();
		}
		if (render == null)
		{
			render = GetComponent<MeshRenderer>();
		}
		if (spline != null)
		{
			spline.AddDrives(this);
		}
	}

	private void OnDisable()
	{
		if (spline != null)
		{
			spline.Remove(this);
		}
	}

	public void OnSplineChange()
	{
		RebuidMesh();
		Debug.Log("RebuidMesh");
	}

	private void Update()
	{
		UpdateProperty();
	}

	public void UpdateData()
	{
		RebuidMesh();
		UpdateProperty();
	}

	private void UpdateProperty()
	{
		filter.sharedMesh = mesh;
		if (mat != null)
		{
			render.sharedMaterial = mat;
		}
	}

	[ContextMenu("RebuidMesh")]
	public void RebuidMesh()
	{
		if (mesh == null)
		{
			mesh = AssetManager.Instance.NewMesh(gameObject.name);
		}
		if (foamEdges == null)
		{
			foamEdges = new List<int>();
		}
		if (foamSegments == null)
		{
			foamSegments = new List<FoamSegmentData>();
		}
		if (foamDrops == null)
		{
			foamDrops = new List<Vector2Int>();
		}
		int num = (edges + 1) * (segments + 1);
		vertex = new List<Vector3>(num);
		triangles = new List<int>(num);
		colors = new List<Color>(num);
		uvs = new List<Vector2>(num);
		normals = new List<Vector3>(num);
		if (spline != null)
		{
			length = spline.PathLength;
		}
		float num2 = 1f / (float)edges;
		float num3 = length / (float)segments;
		for (int i = 0; i <= segments; i++)
		{
			for (int j = 0; j <= edges; j++)
			{
				float num4 = (float)j * num2;
				float num5 = (float)i * num3;
				float num6 = num5 / length;
				if (spline != null)
				{
					num6 = spline.GetFadeByDis(num5);
				}
				float num7 = shapeCurve.Evaluate(num6) * Mathf.Lerp(-0.5f, 0.5f, num4);
				Vector3 point = Vector3.right * num7 * width;
				Vector2 zero = Vector2.zero;
				Color black = Color.black;
				Vector3 normal = Vector3.up;
				zero.y = num6;
				zero.x = num4;
				SetupPointOnPath(num5, ref point, ref normal);
				black.r = ((num4 <= 0f || 1f <= num4) ? 1f : 0f);
				black.g = GetVertexColorG(i);
				black.b = (foamEdges.Contains(j) ? 1f : 0f);
				black.a = GetVertexColorA(i);
				uvs.Add(zero);
				colors.Add(black);
				vertex.Add(point);
				normals.Add(normal);
			}
		}
		for (int k = 0; k < segments; k++)
		{
			for (int l = 0; l < edges; l++)
			{
				int num9;
				int num8 = (num9 = k * (edges + 1) + l) + 1;
				int num10 = num9 + edges + 1;
				int num11 = num8 + edges + 1;
				if (num10 < num)
				{
					triangles.Add(num10);
					triangles.Add(num8);
					triangles.Add(num9);
					if (num11 < num)
					{
						triangles.Add(num11);
						triangles.Add(num8);
						triangles.Add(num10);
					}
				}
			}
		}
		mesh.Clear();
		mesh.vertices = vertex.ToArray();
		mesh.triangles = triangles.ToArray();
		mesh.colors = colors.ToArray();
		mesh.uv = uvs.ToArray();
		mesh.normals = normals.ToArray();
		mesh.RecalculateBounds();
		mesh.MarkDynamic();
	}

	public float SetupPointOnPath(float dis, ref Vector3 point, ref Vector3 normal)
	{
		if (spline == null)
		{
			point += Vector3.forward * dis;
			return dis / length;
		}
		float fadeByDis = spline.GetFadeByDis(dis);
		Vector3 position = spline.GetPosition(fadeByDis, worldSpace);
		Quaternion rotation = spline.GetRotation(fadeByDis, worldSpace);
		point = rotation * point + position;
		normal = rotation * normal;
		return fadeByDis;
	}

	public float GetVertexColorG(int index)
	{
		foreach (FoamSegmentData foamSegment in foamSegments)
		{
			if (foamSegment.index == index)
			{
				return foamSegment.value;
			}
		}
		return 0f;
	}

	public float GetVertexColorA(int index)
	{
		foreach (Vector2Int foamDrop in foamDrops)
		{
			if (foamDrop.y > foamDrop.x && index >= foamDrop.x && index <= foamDrop.y)
			{
				return (float)(index - foamDrop.x) / 1f / (float)(foamDrop.y - foamDrop.x);
			}
		}
		return 0f;
	}

	private void OnValidate()
	{
		if (!Application.isPlaying && !(spline == null))
		{
			spline.AddDrives(this);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (vertex == null || gizmosSize <= 0f)
		{
			return;
		}
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = transform.localToWorldMatrix;
		Color color = Gizmos.color;
		foreach (Vector3 item in vertex)
		{
			Gizmos.DrawSphere(item, gizmosSize * 0.1f);
		}
		Gizmos.color = color;
		Gizmos.matrix = matrix;
	}
}
