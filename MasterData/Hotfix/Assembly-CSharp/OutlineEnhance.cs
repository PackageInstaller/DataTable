using System.Collections.Generic;
using UnityEngine;

public class OutlineEnhance : MonoBehaviour
{
	private void Awake()
	{
		Renderer renderer = gameObject.GetComponent<Renderer>();
		if (renderer == null)
		{
			renderer = gameObject.GetComponentInChildren<Renderer>();
		}
		Mesh mesh = null;
		if (renderer is MeshRenderer)
		{
			mesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
		}
		else if (renderer is SkinnedMeshRenderer)
		{
			mesh = ((SkinnedMeshRenderer)renderer).sharedMesh;
		}
		if (!(mesh != null))
		{
			return;
		}
		Vector3[] normals = mesh.normals;
		Vector3[] vertices = mesh.vertices;
		int[] array = new int[mesh.vertexCount];
		bool[] array2 = new bool[mesh.vertexCount];
		for (int i = 0; i < mesh.vertexCount; i++)
		{
			array[i] = i;
			array2[i] = true;
		}
		List<int> list = new List<int>(mesh.vertexCount / 2);
		for (int j = 0; j < mesh.vertexCount - 1; j++)
		{
			if (!array2[j])
			{
				continue;
			}
			array2[j] = false;
			list.Clear();
			Vector3 vector = normals[j];
			for (int k = j + 1; k < mesh.vertexCount; k++)
			{
				if (vertices[k] == vertices[j])
				{
					vector += normals[k];
					list.Add(k);
					array2[k] = false;
				}
			}
			if (list.Count > 0)
			{
				vector = (normals[j] = (vector / (list.Count + 1)).normalized);
				for (int l = 0; l < list.Count; l++)
				{
					normals[list.get_Item(l)] = vector;
				}
			}
		}
		Color[] array3 = new Color[mesh.vertices.Length];
		for (int m = 0; m < mesh.vertexCount; m++)
		{
			Vector3 vector2 = (normals[m] + Vector3.one) * 0.5f;
			array3[m] = new Color(vector2.x, vector2.y, vector2.z);
		}
		mesh.colors = array3;
	}

	public OutlineEnhance()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
