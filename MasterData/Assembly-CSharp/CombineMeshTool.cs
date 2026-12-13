using System.Collections.Generic;
using UnityEngine;

public static class CombineMeshTool
{
	public static void AutoCombine(MeshRenderer[] _1, GameObject _1)
	{
		if (_1.Length != 0 && !(_1 == null))
		{
			MeshRenderer orAddComponent = _1.GetOrAddComponent<MeshRenderer>();
			MeshFilter orAddComponent2 = _1.GetOrAddComponent<MeshFilter>();
			int num = _1.Length;
			MeshRenderer[] array = new MeshRenderer[num];
			MeshFilter[] array2 = new MeshFilter[num];
			List<Vector2> list = new List<Vector2>();
			for (int i = 0; i < num; i++)
			{
				array[i] = _1[i].GetComponent<MeshRenderer>();
				array2[i] = _1[i].GetComponent<MeshFilter>();
				list.AddRange(array2[i].sharedMesh.uv);
			}
			CombineInstance[] array3 = new CombineInstance[num];
			for (int j = 0; j < array2.Length; j++)
			{
				array3[j].mesh = array2[j].sharedMesh;
				array3[j].transform = _1.transform.worldToLocalMatrix * array2[j].transform.localToWorldMatrix;
				array2[j].gameObject.SetActive(value: false);
			}
			orAddComponent.sharedMaterial = array[0].sharedMaterial;
			Mesh mesh = new Mesh();
			mesh.CombineMeshes(array3, mergeSubMeshes: true);
			mesh.uv = list.ToArray();
			orAddComponent2.mesh = mesh;
		}
	}

	public static void CustomCombine(MeshRenderer[] _1, GameObject _1)
	{
		if (_1.Length == 0 || _1 == null)
		{
			return;
		}
		MeshRenderer orAddComponent = _1.GetOrAddComponent<MeshRenderer>();
		MeshFilter orAddComponent2 = _1.GetOrAddComponent<MeshFilter>();
		int num = _1.Length;
		MeshRenderer[] array = new MeshRenderer[num];
		MeshFilter[] array2 = new MeshFilter[num];
		List<Vector2> list = new List<Vector2>();
		List<Color> list2 = new List<Color>();
		List<int> list3 = new List<int>();
		List<Vector3> list4 = new List<Vector3>();
		List<Vector3> list5 = new List<Vector3>();
		for (int i = 0; i < num; i++)
		{
			array[i] = _1[i].GetComponent<MeshRenderer>();
			array2[i] = _1[i].GetComponent<MeshFilter>();
			list.AddRange(array2[i].sharedMesh.uv);
			list2.AddRange(array2[i].sharedMesh.colors);
			Vector3[] vertices = array2[i].sharedMesh.vertices;
			foreach (Vector3 position in vertices)
			{
				list4.Add(_1.transform.InverseTransformPoint(array2[i].transform.TransformPoint(position)));
			}
			list5.AddRange(array2[i].sharedMesh.normals);
			int num2 = array2[i].sharedMesh.vertices.Length;
			int[] triangles = array2[i].sharedMesh.triangles;
			foreach (int num3 in triangles)
			{
				list3.Add(num2 * i + num3);
			}
			_1[i].gameObject.SetActive(value: false);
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
