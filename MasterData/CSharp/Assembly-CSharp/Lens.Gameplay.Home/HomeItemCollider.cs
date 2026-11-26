using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class HomeItemCollider : MonoBehaviour
{
	public Vector3 offset;

	public Vector2 size;

	public float radius;

	public float height;

	public MeshType meshType = MeshType.Rectangle;

	private const int NUM_SEGMENTS = 24;

	private const float STEP = 15f;

	public void RefreshMesh()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		switch (meshType)
		{
		case MeshType.Circle:
			component.mesh = CircleMesh();
			break;
		case MeshType.Rectangle:
			component.mesh = CubeMesh();
			break;
		}
	}

	public void RefrehOffset()
	{
		if ((bool)transform.parent)
		{
			transform.localPosition = offset;
		}
	}

	private Mesh CircleMesh()
	{
		Vector3 position = transform.position;
		float num = 0f;
		Vector3[] array = new Vector3[48];
		for (int i = 0; i < 24; i++)
		{
			float f = num * (MathF.PI / 180f);
			float num2 = Mathf.Sin(f);
			float num3 = Mathf.Cos(f);
			float x = position.x + num2 * radius;
			float z = position.z - num3 * radius;
			array[i] = new Vector3(x, position.y, z);
			array[i + 24] = new Vector3(x, position.y + height, z);
			num += 15f;
		}
		List<int> list = new List<int>();
		for (int j = 0; j < 24; j++)
		{
			if (j > 0 && j < 23)
			{
				list.Add(0);
				list.Add(j);
				list.Add(j + 1);
				list.Add(24);
				list.Add(j + 1 + 24);
				list.Add(j + 24);
			}
			int num4 = j;
			int item = num4 + 24;
			int num5 = (j + 1) % 24;
			int item2 = num5 + 24;
			list.Add(item);
			list.Add(num5);
			list.Add(num4);
			list.Add(item);
			list.Add(item2);
			list.Add(num5);
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.triangles = list.ToArray();
		mesh.name = "HomeItemCollider CircleMesh";
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();
		mesh.RecalculateTangents();
		return mesh;
	}

	private Mesh CubeMesh()
	{
		Vector2 vector = size / 2f;
		Vector3[] vertices = new Vector3[8]
		{
			new Vector3(0f - vector.x, 0f, vector.y),
			new Vector3(vector.x, 0f, vector.y),
			new Vector3(vector.x, 0f, 0f - vector.y),
			new Vector3(0f - vector.x, 0f, 0f - vector.y),
			new Vector3(0f - vector.x, height, vector.y),
			new Vector3(vector.x, height, vector.y),
			new Vector3(vector.x, height, 0f - vector.y),
			new Vector3(0f - vector.x, height, 0f - vector.y)
		};
		int[] triangles = new int[36]
		{
			0, 1, 4, 4, 1, 5, 2, 6, 1, 1,
			6, 5, 3, 6, 2, 3, 7, 6, 0, 7,
			3, 0, 4, 7, 0, 2, 1, 0, 3, 2,
			4, 6, 7, 4, 5, 6
		};
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.name = "HomeItemCollider CubeMesh";
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();
		mesh.RecalculateTangents();
		return mesh;
	}
}
