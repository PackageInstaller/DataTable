using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.World;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RangeRenderer : MonoBehaviour
{
	public Material material;

	public float angle = 360f;

	public float radius = 2f;

	public float eachAngle = 10f;

	private bool m_CreateMesh;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		if (m_CreateMesh)
		{
			AssetManager.Instance.DestroyNewAsset(GetComponent<MeshFilter>().mesh);
			m_CreateMesh = false;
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

	[ContextMenu("Render")]
	public void Render()
	{
		int num = Mathf.FloorToInt(angle / eachAngle);
		float num2 = angle / (float)num;
		List<Vector3> list = new List<Vector3>();
		list.Add(Vector3.zero);
		float num3 = angle * 0.5f;
		for (int i = 0; i <= num; i++)
		{
			Vector3 item = Quaternion.Euler(0f, num2 * (float)i - num3, 0f) * transform.forward * radius;
			list.Add(item);
		}
		CreateMesh(list);
	}

	private void CreateMesh(List<Vector3> vertices)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("RangeRenderer");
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
}
