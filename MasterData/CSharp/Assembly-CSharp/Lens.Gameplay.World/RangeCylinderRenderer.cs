using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.World;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RangeCylinderRenderer : MonoBehaviour
{
	public Material material;

	public float angle = 360f;

	public float radius = 4f;

	public float height = 1f;

	public float eachAngle = 10f;

	private MeshRenderer m_meshRender;

	private bool m_CreateMesh;

	private const int NUM_SEGMENTS = 24;

	private const float STEP = 15f;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		if (m_CreateMesh)
		{
			m_CreateMesh = false;
			AssetManager.Instance.DestroyNewAsset(GetComponent<MeshFilter>().mesh);
		}
	}

	public bool PositionsInRange(Vector3 pos)
	{
		pos.y = 0f;
		Vector3 position = transform.position;
		position.y = 0f;
		if (Vector3.Distance(pos, position) <= radius)
		{
			position = transform.forward;
			position.y = 0f;
			return Vector3.Angle(pos, position) <= angle * 0.5f;
		}
		return false;
	}

	public bool TransformIsInRange(Transform trans)
	{
		return PositionsInRange(trans.position);
	}

	public void Render(float hideRadius)
	{
		int num = Mathf.FloorToInt(angle / eachAngle);
		float num2 = angle / (float)num;
		List<Vector3> list = new List<Vector3>();
		list.Add(Vector3.zero);
		float num3 = angle * 0.5f;
		for (int i = 0; i <= num; i++)
		{
			Vector3 item = Quaternion.Euler(0f, num2 * (float)i - num3, 0f) * transform.forward * hideRadius;
			list.Add(item);
		}
		CreateMesh(list);
	}

	public void RenderCylinder(float collisionRadius, float height)
	{
		GetComponent<MeshFilter>().mesh = CircleMesh(collisionRadius, height);
	}

	private void CreateMesh(List<Vector3> vertices)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("RangeCylinderRenderer");
		int num = vertices.Count - 2;
		int[] array = new int[3 * num];
		for (int i = 0; i < num; i++)
		{
			array[3 * i] = 0;
			array[3 * i + 1] = i + 1;
			array[3 * i + 2] = i + 2;
		}
		mesh.vertices = vertices.ToArray();
		mesh.triangles = array;
		GetComponent<MeshFilter>().mesh = mesh;
		m_CreateMesh = true;
	}

	private Mesh CircleMesh(float collisionRadius, float height)
	{
		Vector3 localPosition = transform.localPosition;
		float num = 0f;
		Vector3[] array = new Vector3[48];
		for (int i = 0; i < 24; i++)
		{
			float f = num * (MathF.PI / 180f);
			float num2 = Mathf.Sin(f);
			float num3 = Mathf.Cos(f);
			float x = localPosition.x + num2 * collisionRadius;
			float z = localPosition.z - num3 * collisionRadius;
			array[i] = new Vector3(x, localPosition.y, z);
			array[i + 24] = new Vector3(x, localPosition.y + height, z);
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
		Mesh mesh = AssetManager.Instance.NewMesh("RangeCylinderRenderer CircleMesh");
		mesh.vertices = array;
		mesh.triangles = list.ToArray();
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();
		mesh.RecalculateTangents();
		m_CreateMesh = true;
		return mesh;
	}
}
