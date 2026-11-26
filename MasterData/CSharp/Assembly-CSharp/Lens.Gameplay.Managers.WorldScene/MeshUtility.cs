using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene;

public static class MeshUtility
{
	private static RawMeshData GetRawMeshData(Mesh mesh, int submeshID)
	{
		RawMeshData rawMeshData = new RawMeshData();
		rawMeshData.rawSubmeshDatas.Add(new RawSubmeshData());
		SubMeshDescriptor subMesh = mesh.GetSubMesh(submeshID);
		rawMeshData.rawSubmeshDatas.get_Item(0).topology = subMesh.topology;
		int[] indices = mesh.GetIndices(submeshID);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int num in indices)
		{
			if (dictionary.ContainsKey(num))
			{
				rawMeshData.rawSubmeshDatas.get_Item(0).indices.Add(dictionary.get_Item(num));
				continue;
			}
			int count = rawMeshData.positions.Count;
			dictionary.Add(num, count);
			rawMeshData.rawSubmeshDatas.get_Item(0).indices.Add(count);
			rawMeshData.positions.Add(mesh.vertices[num]);
			rawMeshData.normals.Add(mesh.normals[num]);
			rawMeshData.tangents.Add(mesh.tangents[num]);
			if (mesh.colors.Length != 0)
			{
				rawMeshData.colors.Add(mesh.colors[num]);
			}
			if (num < mesh.uv.Length)
			{
				rawMeshData.uv1.Add(mesh.uv[num]);
			}
			else
			{
				Debug.LogError($"{mesh.name}: {num} - {mesh.uv.Length}");
			}
			if (mesh.uv2.Length != 0)
			{
				rawMeshData.uv2.Add(mesh.uv2[num]);
			}
			else
			{
				rawMeshData.uv2.Add(mesh.uv[num]);
			}
		}
		return rawMeshData;
	}

	private static Mesh GetNewMesh(RawMeshData rawMeshData)
	{
		Mesh mesh = new Mesh();
		mesh.name = "MeshUtility";
		mesh.vertices = rawMeshData.positions.ToArray();
		mesh.normals = rawMeshData.normals.ToArray();
		mesh.tangents = rawMeshData.tangents.ToArray();
		mesh.uv = rawMeshData.uv1.ToArray();
		mesh.uv2 = rawMeshData.uv2.ToArray();
		if (rawMeshData.colors.Count > 0)
		{
			mesh.colors = rawMeshData.colors.ToArray();
		}
		mesh.subMeshCount = rawMeshData.rawSubmeshDatas.Count;
		for (int i = 0; i < rawMeshData.rawSubmeshDatas.Count; i++)
		{
			mesh.SetIndices(rawMeshData.rawSubmeshDatas.get_Item(i).indices, rawMeshData.rawSubmeshDatas.get_Item(i).topology, i);
		}
		return mesh;
	}

	public static Mesh CombinewMergedMesh(CombineInstance[] combineInstances)
	{
		if (combineInstances.Length < 1)
		{
			return null;
		}
		List<RawMeshData> list = new List<RawMeshData>();
		for (int i = 0; i < combineInstances.Length; i++)
		{
			CombineInstance combineInstance = combineInstances[i];
			RawMeshData rawMeshData = GetRawMeshData(combineInstance.mesh, combineInstance.subMeshIndex);
			list.Add(rawMeshData);
		}
		RawMeshData rawMeshData2 = new RawMeshData();
		rawMeshData2.rawSubmeshDatas.Add(new RawSubmeshData
		{
			topology = list.get_Item(0).rawSubmeshDatas.get_Item(0).topology
		});
		for (int j = 0; j < combineInstances.Length; j++)
		{
			List<int> list2 = new List<int>();
			for (int k = 0; k < list.get_Item(j).rawSubmeshDatas.get_Item(0).indices.Count / 3; k++)
			{
				int index = k * 3;
				int index2 = k * 3 + 1;
				int index3 = k * 3 + 2;
				list2.Add(list.get_Item(j).rawSubmeshDatas.get_Item(0).indices.get_Item(index));
				list2.Add(list.get_Item(j).rawSubmeshDatas.get_Item(0).indices.get_Item(index2));
				list2.Add(list.get_Item(j).rawSubmeshDatas.get_Item(0).indices.get_Item(index3));
			}
			Matrix4x4 transform = combineInstances[j].transform;
			Vector4 lightmapScaleOffset = combineInstances[j].lightmapScaleOffset;
			int count = rawMeshData2.positions.Count;
			for (int l = 0; l < list2.Count; l++)
			{
				rawMeshData2.rawSubmeshDatas.get_Item(0).indices.Add(list2.get_Item(l) + count);
			}
			rawMeshData2.positions.AddRange(list.get_Item(j).positions);
			for (int m = count; m < rawMeshData2.positions.Count; m++)
			{
				rawMeshData2.positions.set_Item(m, transform.MultiplyPoint3x4(rawMeshData2.positions.get_Item(m)));
			}
			rawMeshData2.normals.AddRange(list.get_Item(j).normals);
			Matrix4x4 transpose = transform.inverse.transpose;
			for (int n = count; n < rawMeshData2.normals.Count; n++)
			{
				rawMeshData2.normals.set_Item(n, transpose.MultiplyPoint3x4(rawMeshData2.normals.get_Item(n)));
			}
			rawMeshData2.tangents.AddRange(list.get_Item(j).tangents);
			rawMeshData2.colors.AddRange(list.get_Item(j).colors);
			rawMeshData2.uv1.AddRange(list.get_Item(j).uv1);
			rawMeshData2.uv2.AddRange(list.get_Item(j).uv2);
			for (int num = count; num < rawMeshData2.uv2.Count; num++)
			{
				rawMeshData2.uv2.set_Item(num, rawMeshData2.uv2.get_Item(num) * new Vector2(lightmapScaleOffset.x, lightmapScaleOffset.y) + new Vector2(lightmapScaleOffset.z, lightmapScaleOffset.w));
			}
		}
		return GetNewMesh(rawMeshData2);
	}
}
