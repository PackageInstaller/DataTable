using System.Collections.Generic;
using UnityEngine;

public static class CombineMeshTool
{
	public static void AutoCombine(MeshRenderer[] p1, GameObject p2)
	{
		if (p1.Length != 0 && !(p2 == null))
		{
			MeshRenderer orAddComponent = p2.GetOrAddComponent<MeshRenderer>();
			MeshFilter orAddComponent2 = p2.GetOrAddComponent<MeshFilter>();
			int num = p1.Length;
			MeshRenderer[] array = new MeshRenderer[num];
			MeshFilter[] array2 = new MeshFilter[num];
			List<Vector2> list = new List<Vector2>();
			for (int i = 0; i < num; i++)
			{
				array[i] = p1[i].GetComponent<MeshRenderer>();
				array2[i] = p1[i].GetComponent<MeshFilter>();
				list.AddRange(array2[i].sharedMesh.uv);
			}
			CombineInstance[] array3 = new CombineInstance[num];
			for (int j = 0; j < array2.Length; j++)
			{
				array3[j].mesh = array2[j].sharedMesh;
				array3[j].transform = p2.transform.worldToLocalMatrix * array2[j].transform.localToWorldMatrix;
				array2[j].gameObject.SetActive(value: false);
			}
			orAddComponent.sharedMaterial = array[0].sharedMaterial;
			Mesh mesh = new Mesh();
			mesh.CombineMeshes(array3, mergeSubMeshes: true);
			mesh.uv = list.ToArray();
			orAddComponent2.mesh = mesh;
		}
	}

	public static void CustomCombine(MeshRenderer[] p1, GameObject p2)
	{
		if (p1.Length == 0 || p2 == null)
		{
			return;
		}
		MeshRenderer orAddComponent = p2.GetOrAddComponent<MeshRenderer>();
		MeshFilter orAddComponent2 = p2.GetOrAddComponent<MeshFilter>();
		int num = p1.Length;
		MeshRenderer[] array = new MeshRenderer[num];
		MeshFilter[] array2 = new MeshFilter[num];
		List<Vector2> list = new List<Vector2>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		List<Vector3> list4 = new List<Vector3>();
		List<Vector3> list5 = new List<Vector3>();
		for (int i = 0; i < num; i++)
		{
			array[i] = p1[i].GetComponent<MeshRenderer>();
			array2[i] = p1[i].GetComponent<MeshFilter>();
			list.AddRange(array2[i].sharedMesh.uv);
			list2.AddRange(array2[i].sharedMesh.colors);
			Vector3[] vertices = array2[i].sharedMesh.vertices;
			foreach (Vector3 position in vertices)
			{
				list4.Add(p2.transform.InverseTransformPoint(array2[i].transform.TransformPoint(position)));
			}
			list5.AddRange(array2[i].sharedMesh.normals);
			int num2 = array2[i].sharedMesh.vertices.Length;
			int[] triangles = array2[i].sharedMesh.triangles;
			foreach (int num3 in triangles)
			{
				list3.Add(num2 * i + num3);
			}
			p1[i].gameObject.SetActive(value: false);
		}
		orAddComponent.sharedMaterial = array[0].sharedMaterial;
		Mesh mesh = new Mesh
		{
			vertices = list4.ToArray(),
			normals = list5.ToArray(),
			triangles = list3.ToArray(),
			uv = list.ToArray(),
			colors = list2.ToArray()
		};
		orAddComponent2.mesh = mesh;
	}
}
