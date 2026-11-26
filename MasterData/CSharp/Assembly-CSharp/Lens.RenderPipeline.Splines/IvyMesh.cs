using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline.Splines;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[AddComponentMenu("Spline/Ivy Mesh", 100)]
[DisallowMultipleComponent]
public class IvyMesh : MonoBehaviour, ISplineChange
{
	[SerializeField]
	private SplinePath spline;

	[SerializeField]
	private Material mat;

	public bool shapeInMesh;

	public bool worldSpace = true;

	[Min(0f)]
	public float radius = 0.1f;

	[Range(3f, 32f)]
	public int edges = 8;

	[Min(1f)]
	public int segments = 16;

	public float length = 1f;

	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve shapeCurve = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	[SerializeField]
	[Range(-1f, 99999f)]
	public int thornSeed;

	[Min(0f)]
	public int thornCount;

	[Min(0f)]
	public float thornHeight;

	[Range(0f, 1f)]
	public float animPos;

	[Range(0f, 10f)]
	public float scaleFade;

	[Range(0f, 10f)]
	public float scorllTexSpeed;

	[Range(0f, 2f)]
	public float gizmosSize;

	private MeshFilter filter;

	private MeshRenderer render;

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

	[NonReorderable]
	[SerializeField]
	private List<int> thornList;

	private MaterialPropertyBlock props;

	private int ID_AnimPos { get; } = Shader.PropertyToID("_AnimPos");

	private int ID_AnimParams { get; } = Shader.PropertyToID("_AnimParams");

	[ContextMenu("Init")]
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

	private void Update()
	{
		UpdateProperty();
	}

	public void OnSplineChange()
	{
		UpdateData();
	}

	public void UpdateData()
	{
		RebuidMesh();
		UpdateProperty();
	}

	private void UpdateProperty()
	{
		if (!(render == null))
		{
			if (props == null)
			{
				props = new MaterialPropertyBlock();
			}
			filter.sharedMesh = mesh;
			render.sharedMaterial = mat;
			render.AZGetPropertyBlock("IvyMesh", props);
			Vector4 zero = Vector4.zero;
			zero.y = scaleFade;
			zero.z = scorllTexSpeed;
			zero.w = thornHeight;
			props.SetFloat(ID_AnimPos, animPos);
			props.SetVector(ID_AnimParams, zero);
			render.AZSetPropertyBlock("IvyMesh", props);
		}
	}

	public void ApplyToMat()
	{
		if (!(mat == null))
		{
			Vector4 zero = Vector4.zero;
			zero.y = scaleFade;
			zero.z = scorllTexSpeed;
			zero.w = thornHeight;
			mat.SetFloat(ID_AnimPos, animPos);
			mat.SetVector(ID_AnimParams, zero);
		}
	}

	[ContextMenu("RandomThorn")]
	public void RandomThorn()
	{
		if (thornCount < 1)
		{
			return;
		}
		if (thornSeed >= 0)
		{
			UnityEngine.Random.InitState(thornSeed);
		}
		int num = (edges + 1) * (segments + 1);
		thornList = new List<int>(thornCount);
		int num2 = num / thornCount;
		for (int i = 0; i < thornCount; i++)
		{
			int num3 = UnityEngine.Random.Range(1, num2 - 1);
			num3 += i * num2;
			if (num3 >= edges)
			{
				if ((num3 + 1) % (edges + 1) == 0)
				{
					num3--;
				}
				if ((num3 + 1) % (edges + 1) == 1)
				{
					num3++;
				}
				thornList.Add(num3);
			}
		}
		UpdateData();
	}

	private void RebuidMesh()
	{
		if (mesh == null)
		{
			mesh = AssetManager.Instance.NewMesh(gameObject.name);
		}
		if (thornList == null)
		{
			thornList = new List<int>();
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
		float num2 = MathF.PI * 2f / (float)edges;
		float num3 = length / (float)segments;
		int num4 = 0;
		if (!shapeInMesh)
		{
			for (int i = 0; i <= segments; i++)
			{
				for (int j = 0; j <= edges; j++)
				{
					float v = (float)j * num2;
					float dis = (float)i * num3;
					Vector3 point = GetPointOnTorus(0f, v);
					Vector3 normal = point;
					Vector2 zero = Vector2.zero;
					float num5 = SetupPointOnPath(dis, ref point, ref normal);
					float g = shapeCurve.Evaluate(num5);
					float b = (thornList.Contains(num4++) ? 1f : 0f);
					Color item = new Color(num5, g, b, 0f);
					zero.y = num5;
					zero.x = (float)j / (float)edges;
					uvs.Add(zero);
					colors.Add(item);
					vertex.Add(point);
					normals.Add(normal);
				}
			}
		}
		else
		{
			for (int k = 0; k <= segments; k++)
			{
				for (int l = 0; l <= edges; l++)
				{
					float v2 = (float)l * num2;
					float num6 = (float)k * num3;
					float num7 = 0f;
					num7 = ((!(spline == null)) ? spline.GetFadeByDis(num6) : (num6 / length));
					float num8 = shapeCurve.Evaluate(num7);
					Vector3 point2 = GetPointOnTorus(0f, v2) * num8;
					Vector3 normal2 = point2;
					Vector2 zero2 = Vector2.zero;
					float num9 = SetupPointOnPath(num6, ref point2, ref normal2);
					Color item2 = new Color(num9, num8, 0f, 0f);
					zero2.y = num9;
					zero2.x = (float)l / (float)edges;
					uvs.Add(zero2);
					colors.Add(item2);
					vertex.Add(point2);
					normals.Add(normal2);
				}
			}
		}
		for (int m = 0; m <= segments; m++)
		{
			for (int n = 0; n < edges; n++)
			{
				int num11;
				int num10 = (num11 = m * (edges + 1) + n) + 1;
				int num12 = num11 + edges + 1;
				int num13 = num10 + edges + 1;
				if (num12 < num)
				{
					triangles.Add(num12);
					triangles.Add(num10);
					triangles.Add(num11);
					if (num13 < num)
					{
						triangles.Add(num13);
						triangles.Add(num10);
						triangles.Add(num12);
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
		if (shapeInMesh)
		{
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
		}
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

	private Vector3 GetPointOnTorus(float u, float v)
	{
		float num = 0f + radius * Mathf.Cos(v);
		Vector3 result = default;
		result.x = radius * Mathf.Sin(v);
		result.y = num * Mathf.Cos(u);
		result.z = num * Mathf.Sin(u);
		return result;
	}
}
