using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CSnap.Gameplay;

public class DrawGizmos : MonoSingleton<DrawGizmos>
{
	private class SphereGizmosInfo
	{
		public float3 center;

		public Color color;

		public float radius;

		public float lifeTimer;

		public float elapseTime;

		public SphereGizmosInfo(float3 _center, float _radius, Color _color, float _lifeTimer)
		{
			center = _center;
			radius = _radius;
			color = _color;
			lifeTimer = _lifeTimer;
		}
	}

	private float drawTime;

	private Vector3 position;

	private Vector3 forward;

	private Mesh tempMesh;

	private Mesh tempMesh2;

	private List<SphereGizmosInfo> sphereGizemos = new List<SphereGizmosInfo>();

	private void OnDrawGizmos()
	{
		if (Time.time < drawTime)
		{
			transform.parent.position = position;
			transform.parent.forward = forward;
			if (tempMesh != null)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawMesh(tempMesh, position + Vector3.up * 0.01f, transform.rotation);
			}
			if (tempMesh2 != null)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawMesh(tempMesh2, position + Vector3.up * 0.01f, transform.rotation);
			}
		}
		for (int num = sphereGizemos.Count - 1; num >= 0; num--)
		{
			Gizmos.color = sphereGizemos.get_Item(num).color;
			Gizmos.DrawSphere(sphereGizemos.get_Item(num).center.ToVector3(), sphereGizemos.get_Item(num).radius);
			sphereGizemos.get_Item(num).elapseTime += Time.deltaTime;
			if (sphereGizemos.get_Item(num).elapseTime > sphereGizemos.get_Item(num).lifeTimer)
			{
				sphereGizemos.RemoveAt(num);
			}
		}
	}

	public void Draw(Vector3 position, Vector3 forward, EScanType scanType, List<int> scanParam)
	{
	}

	public Mesh CreateMesh(float radius, float innerradius, float angledegree, int segments = 60)
	{
		int num = segments * 2 + 2;
		Vector3[] array = new Vector3[num];
		float num3;
		float num2 = (num3 = MathF.PI / 180f * angledegree) / (float)segments;
		for (int i = 0; i < num; i += 2)
		{
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			array[i] = new Vector3(radius * num4, 0f, radius * num5);
			array[i + 1] = new Vector3(innerradius * num4, 0f, innerradius * num5);
			num3 -= num2;
		}
		int num6 = segments * 6;
		int[] array2 = new int[num6];
		int num7 = 0;
		int num8 = 0;
		while (num7 < num6)
		{
			array2[num7] = num8;
			array2[num7 + 1] = num8 + 3;
			array2[num7 + 2] = num8 + 1;
			array2[num7 + 3] = num8 + 2;
			array2[num7 + 4] = num8 + 3;
			array2[num7 + 5] = num8;
			num7 += 6;
			num8 += 2;
		}
		Vector2[] array3 = new Vector2[num];
		for (int j = 0; j < num; j++)
		{
			array3[j] = new Vector2(array[j].x / radius / 2f + 0.5f, array[j].z / radius / 2f + 0.5f);
		}
		return new Mesh
		{
			vertices = array,
			triangles = array2,
			uv = array3
		};
	}

	public Mesh CreateRectMesh(float width, float height)
	{
		float num = width / 2f;
		Mesh mesh = new Mesh();
		List<Vector3> list = new List<Vector3>
		{
			new Vector3(0f - num, 0f, 0f),
			new Vector3(0f - num, 0f, height),
			new Vector3(num, 0f, height),
			new Vector3(num, 0f, 0f)
		};
		List<int> list2 = new List<int> { 0, 1, 2, 0, 2, 3 };
		mesh.vertices = list.ToArray();
		mesh.triangles = list2.ToArray();
		return mesh;
	}

	public void ClearMesh()
	{
		if (tempMesh != null)
		{
			UnityEngine.Object.Destroy(tempMesh);
			tempMesh = null;
		}
		if (tempMesh2 != null)
		{
			UnityEngine.Object.Destroy(tempMesh2);
			tempMesh2 = null;
		}
	}

	public void DrawSphereGizmos(float3 center, float raidus, Color color, float duration = 0f)
	{
		sphereGizemos.Add(new SphereGizmosInfo(center, raidus, color, duration));
	}

	protected override void Dispose()
	{
		ClearMesh();
	}

	private new void OnDestroy()
	{
		ClearMesh();
	}
}
