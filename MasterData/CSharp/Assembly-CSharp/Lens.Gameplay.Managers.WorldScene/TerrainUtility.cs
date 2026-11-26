using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class TerrainUtility
{
	public static Mesh CreatePlaneMesh(int size)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("TerrainUtility");
		float num = 0.5f;
		float num2 = (float)size * num;
		int num3 = size * size;
		int num4 = num3 * 2;
		float num5 = (0f - num2) * 0.5f;
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		float num6 = 1f / (float)size;
		for (int i = 0; i <= size; i++)
		{
			for (int j = 0; j <= size; j++)
			{
				list.Add(new Vector3(num5 + (float)j * num, 0f, num5 + (float)i * num));
				list2.Add(new Vector2((float)j * num6, (float)i * num6));
			}
		}
		mesh.SetVertices(list);
		mesh.SetUVs(0, list2);
		int[] array = new int[num4 * 3];
		for (int k = 0; k < num3; k++)
		{
			int num7 = k * 6;
			int num8 = (array[num7] = k / size * (size + 1) + k % size);
			array[num7 + 1] = num8 + size + 1;
			array[num7 + 2] = num8 + 1;
			array[num7 + 3] = num8 + 1;
			array[num7 + 4] = num8 + size + 1;
			array[num7 + 5] = num8 + size + 2;
		}
		mesh.SetIndices(array, MeshTopology.Triangles, 0);
		mesh.UploadMeshData(markNoLongerReadable: false);
		return mesh;
	}

	public static Mesh CreateCube(float size)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("TerrainUtility-cube");
		List<Vector3> list = new List<Vector3>();
		float num = size * 0.5f;
		list.Add(new Vector3(0f - num, 0f - num, 0f - num));
		list.Add(new Vector3(num, 0f - num, 0f - num));
		list.Add(new Vector3(num, num, 0f - num));
		list.Add(new Vector3(0f - num, num, 0f - num));
		list.Add(new Vector3(0f - num, num, num));
		list.Add(new Vector3(num, num, num));
		list.Add(new Vector3(num, 0f - num, num));
		list.Add(new Vector3(0f - num, 0f - num, num));
		_ = new int[36];
		int[] triangles = new int[36]
		{
			0, 2, 1, 0, 3, 2, 2, 3, 4, 2,
			4, 5, 1, 2, 5, 1, 5, 6, 0, 7,
			4, 0, 4, 3, 5, 4, 7, 5, 7, 6,
			0, 6, 7, 0, 1, 6
		};
		mesh.SetVertices(list);
		mesh.triangles = triangles;
		mesh.UploadMeshData(markNoLongerReadable: false);
		return mesh;
	}

	public static Color EncodeHeight(float height)
	{
		float num = (Mathf.Clamp(height, -1024f, 1024f) + 1024f) * 0.125f;
		float r = Mathf.Floor(num) / 255f;
		float g = num - Mathf.Floor(num);
		return new Color(r, g, 0f, 0f);
	}

	public static Color EncodeNormal(Vector3 normal)
	{
		normal = (normal + Vector3.one) * 0.5f;
		return new Color(normal.x, normal.z, 0f, 0f);
	}
}
