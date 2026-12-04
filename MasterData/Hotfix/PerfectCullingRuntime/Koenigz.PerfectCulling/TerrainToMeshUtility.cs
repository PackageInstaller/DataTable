using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling;

[RequireComponent(typeof(Terrain))]
public class TerrainToMeshUtility : MonoBehaviour
{
	private readonly string EditorOnlyTag = "EditorOnly";

	[Header("Creates double-sided mesh to make it not see-through from the other side.")]
	public bool DoubleSided = true;

	[Range(1f, 2048f)]
	public int MeshResolutionX = 512;

	[Range(1f, 2048f)]
	public int MeshResolutionZ = 512;

	public MeshRenderer meshRendererReference;

	public void CreateOrUpdateMesh()
	{
		Terrain component = GetComponent<Terrain>();
		Mesh mesh = CreateMesh(component, MeshResolutionX, MeshResolutionZ, DoubleSided);
		string text = "Mesh for " + component.name + " [EditorOnly]";
		if (meshRendererReference == null)
		{
			GameObject gameObject = new GameObject(text);
			gameObject.tag = EditorOnlyTag;
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			meshRendererReference = gameObject.AddComponent<MeshRenderer>();
			meshRendererReference.sharedMaterials = new Material[mesh.subMeshCount];
			meshRendererReference.enabled = false;
		}
		else
		{
			meshRendererReference.sharedMaterials = new Material[mesh.subMeshCount];
			MeshFilter component2 = meshRendererReference.GetComponent<MeshFilter>();
			if (component2.sharedMesh != null)
			{
				Object.DestroyImmediate(component2.sharedMesh);
			}
			component2.sharedMesh = mesh;
		}
		meshRendererReference.transform.SetPositionAndRotation(component.transform.position, Quaternion.identity);
	}

	public static Mesh CreateMesh(Terrain terrain, int meshResolutionX, int meshResolutionZ, bool doubleSided)
	{
		string text = "Mesh for " + terrain.name + " [EditorOnly]";
		TerrainData terrainData = terrain.terrainData;
		if (terrainData == null)
		{
			PerfectCullingLogger.LogError("Terrain data is null.");
			return null;
		}
		float num = terrainData.size.x / (float)meshResolutionX;
		float num2 = terrainData.size.z / (float)meshResolutionZ;
		Mesh mesh = new Mesh();
		mesh.indexFormat = IndexFormat.UInt32;
		mesh.name = text;
		bool[,] rawHoles = terrain.terrainData.GetHoles(0, 0, terrainData.heightmapResolution - 1, terrainData.heightmapResolution - 1);
		List<Vector3> list = new List<Vector3>((meshResolutionX + 1) * (meshResolutionZ + 1));
		int num3 = 0;
		for (int i = 0; i <= meshResolutionZ; i++)
		{
			int num4 = 0;
			while (num4 <= meshResolutionX)
			{
				float y = terrain.SampleHeight(new Vector3((float)num4 * num, 0f, (float)i * num2) + terrain.transform.position);
				list.Add(new Vector3((float)num4 * num, y, (float)i * num2));
				num4++;
				num3++;
			}
		}
		mesh.vertices = list.ToArray();
		int[] array = null;
		if (doubleSided)
		{
			array = new int[meshResolutionX * meshResolutionZ * 6 * 2];
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			while (num7 < meshResolutionZ)
			{
				int num8 = 0;
				while (num8 < meshResolutionX)
				{
					if (IsHole(num8, num7))
					{
						array[num5] = num6;
						array[num5 + 1] = num6;
						array[num5 + 2] = num6;
						array[num5 + 3] = num6;
						array[num5 + 4] = num6;
						array[num5 + 5] = num6;
						num5 += 6;
						array[num5 + 5] = num6;
						array[num5 + 4] = num6;
						array[num5 + 3] = num6;
						array[num5 + 2] = num6;
						array[num5 + 1] = num6;
						array[num5] = num6;
					}
					else
					{
						array[num5] = num6;
						array[num5 + 1] = num6 + meshResolutionX + 1;
						array[num5 + 2] = num6 + 1;
						array[num5 + 3] = num6 + 1;
						array[num5 + 4] = num6 + meshResolutionX + 1;
						array[num5 + 5] = num6 + meshResolutionX + 2;
						num5 += 6;
						array[num5 + 5] = num6;
						array[num5 + 4] = num6 + meshResolutionX + 1;
						array[num5 + 3] = num6 + 1;
						array[num5 + 2] = num6 + 1;
						array[num5 + 1] = num6 + meshResolutionX + 1;
						array[num5] = num6 + meshResolutionX + 2;
					}
					num8++;
					num5 += 6;
					num6++;
				}
				num7++;
				num6++;
			}
		}
		else
		{
			array = new int[meshResolutionX * meshResolutionZ * 6];
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			while (num11 < meshResolutionZ)
			{
				int num12 = 0;
				while (num12 < meshResolutionX)
				{
					if (IsHole(num12, num11))
					{
						array[num9] = num10;
						array[num9 + 1] = num10;
						array[num9 + 2] = num10;
						array[num9 + 3] = num10;
						array[num9 + 4] = num10;
						array[num9 + 5] = num10;
					}
					else
					{
						array[num9] = num10;
						array[num9 + 3] = (array[num9 + 2] = num10 + 1);
						array[num9 + 4] = (array[num9 + 1] = num10 + meshResolutionX + 1);
						array[num9 + 5] = num10 + meshResolutionX + 2;
					}
					num12++;
					num9 += 6;
					num10++;
				}
				num11++;
				num10++;
			}
		}
		mesh.triangles = array;
		int num13 = 64;
		int num14 = array.Length;
		int num15 = 0;
		mesh.subMeshCount = num13;
		int num16 = Mathf.CeilToInt((float)num14 / (float)num13);
		for (int j = 0; j < num13; j++)
		{
			if (num16 > num14)
			{
				num16 = num14;
			}
			if (num16 % 3 != 0)
			{
				num16 += 3 - num16 % 3;
			}
			mesh.SetSubMesh(j, new SubMeshDescriptor(num15, num16));
			num15 += num16;
			num14 -= num16;
		}
		mesh.RecalculateBounds();
		return mesh;
		bool IsHole(int x, int num17)
		{
			float f = Mathf.Lerp(0f, terrain.terrainData.heightmapResolution - 2, (float)x / (float)meshResolutionX);
			float f2 = Mathf.Lerp(0f, terrain.terrainData.heightmapResolution - 2, (float)num17 / (float)meshResolutionZ);
			int num18 = Mathf.FloorToInt(f);
			int num19 = Mathf.FloorToInt(f2);
			int num20 = Mathf.CeilToInt(f);
			int num21 = Mathf.CeilToInt(f2);
			bool flag = !rawHoles[num19, num18];
			bool flag2 = !rawHoles[num21, num20];
			return flag | flag2;
		}
	}
}
