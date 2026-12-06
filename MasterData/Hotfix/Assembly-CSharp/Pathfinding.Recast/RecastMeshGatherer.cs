using System;
using System.Collections.Generic;
using Pathfinding.Util;
using Pathfinding.Voxels;
using UnityEngine;

namespace Pathfinding.Recast;

internal class RecastMeshGatherer
{
	private class CapsuleCache
	{
		public int rows;

		public float height;

		public Vector3[] verts;

		public int[] tris;
	}

	private readonly int terrainSampleSize;

	private readonly LayerMask mask;

	private readonly List<string> tagMask;

	private readonly float colliderRasterizeDetail;

	private readonly Bounds bounds;

	private static readonly int[] BoxColliderTris = new int[36]
	{
		0, 1, 2, 0, 2, 3, 6, 5, 4, 7,
		6, 4, 0, 5, 1, 0, 4, 5, 1, 6,
		2, 1, 5, 6, 2, 7, 3, 2, 6, 7,
		3, 4, 0, 3, 7, 4
	};

	private static readonly Vector3[] BoxColliderVerts = new Vector3[8]
	{
		new Vector3(-1f, -1f, -1f),
		new Vector3(1f, -1f, -1f),
		new Vector3(1f, -1f, 1f),
		new Vector3(-1f, -1f, 1f),
		new Vector3(-1f, 1f, -1f),
		new Vector3(1f, 1f, -1f),
		new Vector3(1f, 1f, 1f),
		new Vector3(-1f, 1f, 1f)
	};

	private List<CapsuleCache> capsuleCache = new List<CapsuleCache>();

	public RecastMeshGatherer(Bounds bounds, int terrainSampleSize, LayerMask mask, List<string> tagMask, float colliderRasterizeDetail)
	{
		terrainSampleSize = Math.Max(terrainSampleSize, 1);
		this.bounds = bounds;
		this.terrainSampleSize = terrainSampleSize;
		this.mask = mask;
		this.tagMask = tagMask ?? new List<string>();
		this.colliderRasterizeDetail = colliderRasterizeDetail;
	}

	private static List<MeshFilter> FilterMeshes(MeshFilter[] meshFilters, List<string> tagMask, LayerMask layerMask)
	{
		List<MeshFilter> list = new List<MeshFilter>(meshFilters.Length / 3);
		foreach (MeshFilter meshFilter in meshFilters)
		{
			Renderer component = meshFilter.GetComponent<Renderer>();
			if (component != null && meshFilter.sharedMesh != null && component.enabled && (((1 << meshFilter.gameObject.layer) & (int)layerMask) != 0 || tagMask.Contains(meshFilter.tag)) && meshFilter.GetComponent<RecastMeshObj>() == null)
			{
				list.Add(meshFilter);
			}
		}
		return list;
	}

	public void CollectSceneMeshes(List<RasterizationMesh> meshes)
	{
		if (tagMask.Count <= 0 && (int)mask == 0)
		{
			return;
		}
		List<MeshFilter> list = FilterMeshes(UnityEngine.Object.FindObjectsOfType<MeshFilter>(), tagMask, mask);
		Dictionary<Mesh, Vector3[]> dictionary = new Dictionary<Mesh, Vector3[]>();
		Dictionary<Mesh, int[]> dictionary2 = new Dictionary<Mesh, int[]>();
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			MeshFilter meshFilter = list.get_Item(i);
			Renderer component = meshFilter.GetComponent<Renderer>();
			if (component.isPartOfStaticBatch)
			{
				flag = true;
			}
			else if (component.bounds.Intersects(bounds))
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				RasterizationMesh rasterizationMesh;
				if (dictionary.ContainsKey(sharedMesh))
				{
					rasterizationMesh = new RasterizationMesh(dictionary.get_Item(sharedMesh), dictionary2.get_Item(sharedMesh), component.bounds);
				}
				else
				{
					rasterizationMesh = new RasterizationMesh(sharedMesh.vertices, sharedMesh.triangles, component.bounds);
					dictionary.set_Item(sharedMesh, rasterizationMesh.vertices);
					dictionary2.set_Item(sharedMesh, rasterizationMesh.triangles);
				}
				rasterizationMesh.matrix = component.localToWorldMatrix;
				rasterizationMesh.original = meshFilter;
				meshes.Add(rasterizationMesh);
			}
		}
	}

	public void CollectRecastMeshObjs(List<RasterizationMesh> buffer)
	{
		List<RecastMeshObj> list = ListPool<RecastMeshObj>.Claim();
		RecastMeshObj.GetAllInBounds(list, bounds);
		Dictionary<Mesh, Vector3[]> dictionary = new Dictionary<Mesh, Vector3[]>();
		Dictionary<Mesh, int[]> dictionary2 = new Dictionary<Mesh, int[]>();
		for (int i = 0; i < list.Count; i++)
		{
			MeshFilter meshFilter = list.get_Item(i).GetMeshFilter();
			Renderer renderer = ((meshFilter != null) ? meshFilter.GetComponent<Renderer>() : null);
			if (meshFilter != null && renderer != null)
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				RasterizationMesh rasterizationMesh;
				if (dictionary.ContainsKey(sharedMesh))
				{
					rasterizationMesh = new RasterizationMesh(dictionary.get_Item(sharedMesh), dictionary2.get_Item(sharedMesh), renderer.bounds);
				}
				else
				{
					rasterizationMesh = new RasterizationMesh(sharedMesh.vertices, sharedMesh.triangles, renderer.bounds);
					dictionary.set_Item(sharedMesh, rasterizationMesh.vertices);
					dictionary2.set_Item(sharedMesh, rasterizationMesh.triangles);
				}
				rasterizationMesh.matrix = renderer.localToWorldMatrix;
				rasterizationMesh.original = meshFilter;
				rasterizationMesh.area = list.get_Item(i).area;
				buffer.Add(rasterizationMesh);
				continue;
			}
			Collider collider = list.get_Item(i).GetCollider();
			if (collider == null)
			{
				Debug.LogError("RecastMeshObject (" + list.get_Item(i).gameObject.name + ") didn't have a collider or MeshFilter+Renderer attached", list.get_Item(i).gameObject);
				continue;
			}
			RasterizationMesh rasterizationMesh2 = RasterizeCollider(collider);
			if (rasterizationMesh2 != null)
			{
				rasterizationMesh2.area = list.get_Item(i).area;
				buffer.Add(rasterizationMesh2);
			}
		}
		capsuleCache.Clear();
		ListPool<RecastMeshObj>.Release(list);
	}

	public void CollectTerrainMeshes(bool rasterizeTrees, float desiredChunkSize, List<RasterizationMesh> result)
	{
		Terrain[] activeTerrains = Terrain.activeTerrains;
		if (activeTerrains.Length == 0)
		{
			return;
		}
		for (int i = 0; i < activeTerrains.Length; i++)
		{
			if (!(activeTerrains[i].terrainData == null))
			{
				GenerateTerrainChunks(activeTerrains[i], bounds, desiredChunkSize, result);
				if (rasterizeTrees)
				{
					CollectTreeMeshes(activeTerrains[i], result);
				}
			}
		}
	}

	private void GenerateTerrainChunks(Terrain terrain, Bounds bounds, float desiredChunkSize, List<RasterizationMesh> result)
	{
		TerrainData terrainData = terrain.terrainData;
		if (terrainData == null)
		{
			throw new ArgumentException("Terrain contains no terrain data");
		}
		Vector3 position = terrain.GetPosition();
		Vector3 center = position + terrainData.size * 0.5f;
		if (!new Bounds(center, terrainData.size).Intersects(bounds))
		{
			return;
		}
		int heightmapResolution = terrainData.heightmapResolution;
		int heightmapResolution2 = terrainData.heightmapResolution;
		float[,] heights = terrainData.GetHeights(0, 0, heightmapResolution, heightmapResolution2);
		Vector3 heightmapScale = terrainData.heightmapScale;
		heightmapScale.y = terrainData.size.y;
		int num = Mathf.CeilToInt(Mathf.Max(desiredChunkSize / (heightmapScale.x * (float)terrainSampleSize), 12f)) * terrainSampleSize;
		int num2 = Mathf.CeilToInt(Mathf.Max(desiredChunkSize / (heightmapScale.z * (float)terrainSampleSize), 12f)) * terrainSampleSize;
		for (int i = 0; i < heightmapResolution2; i += num2)
		{
			for (int j = 0; j < heightmapResolution; j += num)
			{
				int num3 = Mathf.Min(num, heightmapResolution - j);
				int num4 = Mathf.Min(num2, heightmapResolution2 - i);
				Vector3 min = position + new Vector3((float)i * heightmapScale.x, 0f, (float)j * heightmapScale.z);
				Vector3 max = position + new Vector3((float)(i + num4) * heightmapScale.x, heightmapScale.y, (float)(j + num3) * heightmapScale.z);
				Bounds bounds2 = default;
				bounds2.SetMinMax(min, max);
				if (bounds2.Intersects(bounds))
				{
					RasterizationMesh item = GenerateHeightmapChunk(heights, heightmapScale, position, j, i, num3, num4, terrainSampleSize);
					result.Add(item);
				}
			}
		}
	}

	private static int CeilDivision(int lhs, int rhs)
	{
		return (lhs + rhs - 1) / rhs;
	}

	private RasterizationMesh GenerateHeightmapChunk(float[,] heights, Vector3 sampleSize, Vector3 offset, int x0, int z0, int width, int depth, int stride)
	{
		int num = CeilDivision(width, terrainSampleSize) + 1;
		int num2 = CeilDivision(depth, terrainSampleSize) + 1;
		int length = heights.GetLength(0);
		int length2 = heights.GetLength(1);
		int num3 = num * num2;
		Vector3[] array = ArrayPool<Vector3>.Claim(num3);
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				int num4 = Math.Min(x0 + j * stride, length - 1);
				int num5 = Math.Min(z0 + i * stride, length2 - 1);
				array[i * num + j] = new Vector3((float)num5 * sampleSize.x, heights[num4, num5] * sampleSize.y, (float)num4 * sampleSize.z) + offset;
			}
		}
		int num6 = (num - 1) * (num2 - 1) * 2 * 3;
		int[] array2 = ArrayPool<int>.Claim(num6);
		int num7 = 0;
		for (int k = 0; k < num2 - 1; k++)
		{
			for (int l = 0; l < num - 1; l++)
			{
				array2[num7] = k * num + l;
				array2[num7 + 1] = k * num + l + 1;
				array2[num7 + 2] = (k + 1) * num + l + 1;
				num7 += 3;
				array2[num7] = k * num + l;
				array2[num7 + 1] = (k + 1) * num + l + 1;
				array2[num7 + 2] = (k + 1) * num + l;
				num7 += 3;
			}
		}
		RasterizationMesh rasterizationMesh = new RasterizationMesh(array, array2, default);
		rasterizationMesh.numVertices = num3;
		rasterizationMesh.numTriangles = num6;
		rasterizationMesh.pool = true;
		rasterizationMesh.RecalculateBounds();
		return rasterizationMesh;
	}

	private void CollectTreeMeshes(Terrain terrain, List<RasterizationMesh> result)
	{
		TerrainData terrainData = terrain.terrainData;
		for (int i = 0; i < terrainData.treeInstances.Length; i++)
		{
			TreeInstance treeInstance = terrainData.treeInstances[i];
			TreePrototype treePrototype = terrainData.treePrototypes[treeInstance.prototypeIndex];
			if (treePrototype.prefab == null)
			{
				continue;
			}
			Collider component = treePrototype.prefab.GetComponent<Collider>();
			Vector3 pos = terrain.transform.position + Vector3.Scale(treeInstance.position, terrainData.size);
			if (component == null)
			{
				Bounds bounds = new Bounds(terrain.transform.position + Vector3.Scale(treeInstance.position, terrainData.size), new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale));
				Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale) * 0.5f);
				RasterizationMesh item = new RasterizationMesh(BoxColliderVerts, BoxColliderTris, bounds, matrix);
				result.Add(item);
				continue;
			}
			RasterizationMesh rasterizationMesh = RasterizeCollider(component, Matrix4x4.TRS(s: new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale), pos: pos, q: Quaternion.identity));
			if (rasterizationMesh != null)
			{
				rasterizationMesh.RecalculateBounds();
				result.Add(rasterizationMesh);
			}
		}
	}

	public void CollectColliderMeshes(List<RasterizationMesh> result)
	{
		Collider[] array = Physics.OverlapSphere(bounds.center, bounds.size.magnitude, -1, QueryTriggerInteraction.Ignore);
		if (tagMask.Count > 0 || (int)mask != 0)
		{
			foreach (Collider collider in array)
			{
				if (((((int)mask >> collider.gameObject.layer) & 1) != 0 || tagMask.Contains(collider.tag)) && collider.enabled && !collider.isTrigger && collider.bounds.Intersects(bounds) && collider.GetComponent<RecastMeshObj>() == null)
				{
					RasterizationMesh rasterizationMesh = RasterizeCollider(collider);
					if (rasterizationMesh != null)
					{
						result.Add(rasterizationMesh);
					}
				}
			}
		}
		capsuleCache.Clear();
	}

	private RasterizationMesh RasterizeCollider(Collider col)
	{
		return RasterizeCollider(col, col.transform.localToWorldMatrix);
	}

	private RasterizationMesh RasterizeCollider(Collider col, Matrix4x4 localToWorldMatrix)
	{
		RasterizationMesh result = null;
		if (col is BoxCollider)
		{
			result = RasterizeBoxCollider(col as BoxCollider, localToWorldMatrix);
		}
		else if (col is SphereCollider || col is CapsuleCollider)
		{
			SphereCollider sphereCollider = col as SphereCollider;
			CapsuleCollider capsuleCollider = col as CapsuleCollider;
			float num = ((sphereCollider != null) ? sphereCollider.radius : capsuleCollider.radius);
			float height = ((sphereCollider != null) ? 0f : (capsuleCollider.height * 0.5f / num - 1f));
			Quaternion q = Quaternion.identity;
			if (capsuleCollider != null)
			{
				q = Quaternion.Euler((capsuleCollider.direction == 2) ? 90 : 0, 0f, (capsuleCollider.direction == 0) ? 90 : 0);
			}
			Matrix4x4 matrix4x = Matrix4x4.TRS((sphereCollider != null) ? sphereCollider.center : capsuleCollider.center, q, Vector3.one * num);
			matrix4x = localToWorldMatrix * matrix4x;
			result = RasterizeCapsuleCollider(num, height, col.bounds, matrix4x);
		}
		else if (col is MeshCollider)
		{
			MeshCollider meshCollider = col as MeshCollider;
			if (meshCollider.sharedMesh != null)
			{
				result = new RasterizationMesh(meshCollider.sharedMesh.vertices, meshCollider.sharedMesh.triangles, meshCollider.bounds, localToWorldMatrix);
			}
		}
		return result;
	}

	private RasterizationMesh RasterizeBoxCollider(BoxCollider collider, Matrix4x4 localToWorldMatrix)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(collider.center, Quaternion.identity, collider.size * 0.5f);
		matrix4x = localToWorldMatrix * matrix4x;
		return new RasterizationMesh(BoxColliderVerts, BoxColliderTris, collider.bounds, matrix4x);
	}

	private RasterizationMesh RasterizeCapsuleCollider(float radius, float height, Bounds bounds, Matrix4x4 localToWorldMatrix)
	{
		int num = Mathf.Max(4, Mathf.RoundToInt(colliderRasterizeDetail * Mathf.Sqrt(localToWorldMatrix.MultiplyVector(Vector3.one).magnitude)));
		_ = 100;
		int num2 = num;
		CapsuleCache capsuleCache = null;
		for (int i = 0; i < this.capsuleCache.Count; i++)
		{
			CapsuleCache capsuleCache2 = this.capsuleCache.get_Item(i);
			if (capsuleCache2.rows == num && Mathf.Approximately(capsuleCache2.height, height))
			{
				capsuleCache = capsuleCache2;
			}
		}
		Vector3[] array;
		if (capsuleCache == null)
		{
			array = new Vector3[num * num2 + 2];
			List<int> list = new List<int>();
			array[array.Length - 1] = Vector3.up;
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num2; k++)
				{
					array[k + j * num2] = new Vector3(Mathf.Cos((float)k * MathF.PI * 2f / (float)num2) * Mathf.Sin((float)j * MathF.PI / (float)(num - 1)), Mathf.Cos((float)j * MathF.PI / (float)(num - 1)) + ((j < num / 2) ? height : (0f - height)), Mathf.Sin((float)k * MathF.PI * 2f / (float)num2) * Mathf.Sin((float)j * MathF.PI / (float)(num - 1)));
				}
			}
			array[array.Length - 2] = Vector3.down;
			int num3 = 0;
			int item = num2 - 1;
			while (num3 < num2)
			{
				list.Add(array.Length - 1);
				list.Add(item);
				list.Add(num3);
				item = num3++;
			}
			for (int l = 1; l < num; l++)
			{
				int num4 = 0;
				int num5 = num2 - 1;
				while (num4 < num2)
				{
					list.Add(l * num2 + num4);
					list.Add(l * num2 + num5);
					list.Add((l - 1) * num2 + num4);
					list.Add((l - 1) * num2 + num5);
					list.Add((l - 1) * num2 + num4);
					list.Add(l * num2 + num5);
					num5 = num4++;
				}
			}
			int num6 = 0;
			int num7 = num2 - 1;
			while (num6 < num2)
			{
				list.Add(array.Length - 2);
				list.Add((num - 1) * num2 + num7);
				list.Add((num - 1) * num2 + num6);
				num7 = num6++;
			}
			capsuleCache = new CapsuleCache();
			capsuleCache.rows = num;
			capsuleCache.height = height;
			capsuleCache.verts = array;
			capsuleCache.tris = list.ToArray();
			this.capsuleCache.Add(capsuleCache);
		}
		array = capsuleCache.verts;
		int[] tris = capsuleCache.tris;
		return new RasterizationMesh(array, tris, bounds, localToWorldMatrix);
	}
}
