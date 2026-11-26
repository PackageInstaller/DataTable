using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSimpleTerrainMono : MonoBehaviour
{
	public Transform areaPad;

	[SerializeField]
	public List<Vector3> verticesList = new List<Vector3>();

	[InspectorName("地块水平")]
	public bool useConstGroundY;

	public float ComputeDropPoint(Vector3 P)
	{
		if (useConstGroundY)
		{
			return verticesList.get_Item(0).y;
		}
		Vector3 vector = verticesList.get_Item(0);
		Vector3 vector2 = verticesList.get_Item(1);
		Vector3 vector3 = verticesList.get_Item(2);
		Vector3 lhs = vector2 - vector;
		Vector3 rhs = vector3 - vector;
		Vector3 normalized = Vector3.Cross(lhs, rhs).normalized;
		float x = normalized.x;
		float y = normalized.y;
		float z = normalized.z;
		if (Mathf.Abs(y) < 1E-06f)
		{
			Vector3 vector4 = vector;
			float num = Vector3.Dot(P - vector4, normalized);
			return (P - num * normalized).y;
		}
		float num2 = (0f - x) * vector.x - y * vector.y - z * vector.z;
		return ((0f - x) * P.x - z * P.z - num2) / y;
	}

	public void LoadVertices()
	{
		verticesList.Clear();
		MeshFilter component = areaPad.gameObject.GetComponent<MeshFilter>();
		Vector3[] array = new Vector3[4];
		if (component != null)
		{
			Vector3[] vertices = component.sharedMesh.vertices;
			if (vertices.Length == 4)
			{
				for (int i = 0; i < 4; i++)
				{
					array[i] = areaPad.TransformPoint(vertices[i]);
				}
			}
			MeshRenderer component2 = areaPad.gameObject.GetComponent<MeshRenderer>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
		}
		verticesList.AddRange(array);
	}
}
