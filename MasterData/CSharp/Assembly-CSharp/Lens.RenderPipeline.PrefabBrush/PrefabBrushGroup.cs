using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.RenderPipeline.PrefabBrush;

public class PrefabBrushGroup
{
	private struct LODLevelInfo
	{
		public Mesh mesh;

		public Material[] materials;

		public ShadowCastingMode shadowCastingMode;

		public float screenRelativeTransitionHeight;
	}

	private struct PatchEntry
	{
		public PrefabBrushRenderer[] renderers;

		public PatchGroup data;
	}

	public static float CullDistance = 512f;

	private static readonly float TILE_RADIUS = (float)Const.GRID_SIZE * 0.70711f;

	private LODLevelInfo[] lodLevels;

	private float lodGroupSize;

	private Dictionary<Vector2Int, PatchEntry> rendererMap;

	private List<PatchObject>[] lodTempLists;

	private float[] lodDistanceSqrThresholds;

	private readonly Plane[] frustumPlanes = new Plane[6];

	private bool hasCameraState;

	private bool needsFullLodRebuild = true;

	private int lastCameraInstanceId;

	private Matrix4x4 lastCameraWorldToCameraMatrix;

	private Matrix4x4 lastCameraProjectionMatrix;

	private float lastCullDistance = float.NaN;

	private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("PrefabBrush.Group.Update");

	private static readonly ProfilerMarker SingleLodUpdateMarker = new ProfilerMarker("PrefabBrush.Group.SingleLodUpdate");

	private static readonly ProfilerMarker CameraResolveMarker = new ProfilerMarker("PrefabBrush.Group.ResolveCamera");

	private static readonly ProfilerMarker EnsureLodListsMarker = new ProfilerMarker("PrefabBrush.Group.EnsureLodLists");

	private static readonly ProfilerMarker UpdateLodThresholdsMarker = new ProfilerMarker("PrefabBrush.Group.UpdateLodThresholds");

	private static readonly ProfilerMarker TileMarker = new ProfilerMarker("PrefabBrush.Group.Tile");

	private static readonly ProfilerMarker TileCullMarker = new ProfilerMarker("PrefabBrush.Group.Tile.Cull");

	private static readonly ProfilerMarker TileFrustumCullMarker = new ProfilerMarker("PrefabBrush.Group.Tile.FrustumCull");

	private static readonly ProfilerMarker TileClearLodListsMarker = new ProfilerMarker("PrefabBrush.Group.Tile.ClearLodLists");

	private static readonly ProfilerMarker TileAssignLodsMarker = new ProfilerMarker("PrefabBrush.Group.Tile.AssignLods");

	private static readonly ProfilerMarker TileFlushAndRenderMarker = new ProfilerMarker("PrefabBrush.Group.Tile.FlushAndRender");

	public PrefabBrushGroup(GameObject prefab)
	{
		if (!(prefab == null))
		{
			rendererMap = new Dictionary<Vector2Int, PatchEntry>();
			LODGroup component = prefab.GetComponent<LODGroup>();
			if (component != null)
			{
				InitFromLODGroup(component, prefab);
			}
			else
			{
				InitFromRenderer(prefab);
			}
		}
	}

	private void InitFromLODGroup(LODGroup lodGroup, GameObject prefab)
	{
		lodGroupSize = lodGroup.size;
		LOD[] lODs = lodGroup.GetLODs();
		List<LODLevelInfo> list = new List<LODLevelInfo>();
		LOD[] array = lODs;
		for (int i = 0; i < array.Length; i++)
		{
			LOD lOD = array[i];
			if (lOD.renderers == null || lOD.renderers.Length == 0)
			{
				continue;
			}
			MeshRenderer meshRenderer = null;
			MeshFilter meshFilter = null;
			for (int j = 0; j < lOD.renderers.Length; j++)
			{
				if (lOD.renderers[j] == null)
				{
					continue;
				}
				meshRenderer = lOD.renderers[j] as MeshRenderer;
				if (meshRenderer != null)
				{
					meshFilter = meshRenderer.GetComponent<MeshFilter>();
					if (meshFilter != null && meshFilter.sharedMesh != null)
					{
						break;
					}
					meshRenderer = null;
					meshFilter = null;
				}
			}
			if (!(meshRenderer == null) && !(meshFilter == null))
			{
				list.Add(new LODLevelInfo
				{
					mesh = meshFilter.sharedMesh,
					materials = meshRenderer.sharedMaterials,
					shadowCastingMode = meshRenderer.shadowCastingMode,
					screenRelativeTransitionHeight = lOD.screenRelativeTransitionHeight
				});
			}
		}
		if (list.Count > 0)
		{
			lodLevels = list.ToArray();
		}
		else
		{
			InitFromRenderer(prefab);
		}
	}

	private void InitFromRenderer(GameObject prefab)
	{
		MeshRenderer componentInChildren = prefab.GetComponentInChildren<MeshRenderer>();
		if (!(componentInChildren == null))
		{
			MeshFilter componentInChildren2 = prefab.GetComponentInChildren<MeshFilter>();
			if (!(componentInChildren2 == null))
			{
				lodGroupSize = 0f;
				lodLevels = new LODLevelInfo[1]
				{
					new LODLevelInfo
					{
						mesh = componentInChildren2.sharedMesh,
						materials = componentInChildren.sharedMaterials,
						shadowCastingMode = componentInChildren.shadowCastingMode,
						screenRelativeTransitionHeight = 0f
					}
				};
			}
		}
	}

	public void Dispose()
	{
		if (rendererMap == null)
		{
			return;
		}
		foreach (KeyValuePair<Vector2Int, PatchEntry> item in rendererMap)
		{
			PrefabBrushRenderer[] renderers = item.Value.renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i]?.Dispose();
			}
		}
		rendererMap.Clear();
	}

	public void Update()
	{
		using (UpdateMarker.Auto())
		{
			if (rendererMap == null || lodLevels == null)
			{
				return;
			}
			if (lodLevels.Length <= 1)
			{
				using (SingleLodUpdateMarker.Auto())
				{
					foreach (KeyValuePair<Vector2Int, PatchEntry> item in rendererMap)
					{
						item.Value.renderers[0].Update();
					}
					return;
				}
			}
			Camera main;
			using (CameraResolveMarker.Auto())
			{
				main = Camera.main;
			}
			if (main == null)
			{
				using (SingleLodUpdateMarker.Auto())
				{
					foreach (KeyValuePair<Vector2Int, PatchEntry> item2 in rendererMap)
					{
						item2.Value.renderers[0].Update();
					}
					return;
				}
			}
			Vector3 position = main.transform.position;
			bool flag = UpdateCameraState(main);
			bool flag2 = false;
			if (flag)
			{
				GeometryUtility.CalculateFrustumPlanes(main, frustumPlanes);
				flag2 = true;
				using (EnsureLodListsMarker.Auto())
				{
					EnsureLodTempLists();
				}
				using (UpdateLodThresholdsMarker.Auto())
				{
					UpdateLodDistanceSqrThresholds(main);
				}
			}
			foreach (KeyValuePair<Vector2Int, PatchEntry> item3 in rendererMap)
			{
				PatchEntry value = item3.Value;
				bool flag3 = flag || value.data.dirty;
				if (flag3 && !flag2)
				{
					GeometryUtility.CalculateFrustumPlanes(main, frustumPlanes);
					flag2 = true;
					using (EnsureLodListsMarker.Auto())
					{
						EnsureLodTempLists();
					}
					using (UpdateLodThresholdsMarker.Auto())
					{
						UpdateLodDistanceSqrThresholds(main);
					}
				}
				using (TileMarker.Auto())
				{
					if (flag3)
					{
						RebuildAndRenderTile(item3.Key, value, position);
					}
					else
					{
						RenderTile(value);
					}
				}
			}
		}
	}

	private bool UpdateCameraState(Camera camera)
	{
		int instanceID = camera.GetInstanceID();
		Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
		Matrix4x4 projectionMatrix = camera.projectionMatrix;
		bool result = needsFullLodRebuild || !hasCameraState || lastCameraInstanceId != instanceID || lastCameraWorldToCameraMatrix != worldToCameraMatrix || lastCameraProjectionMatrix != projectionMatrix || !Mathf.Approximately(lastCullDistance, CullDistance);
		hasCameraState = true;
		needsFullLodRebuild = false;
		lastCameraInstanceId = instanceID;
		lastCameraWorldToCameraMatrix = worldToCameraMatrix;
		lastCameraProjectionMatrix = projectionMatrix;
		lastCullDistance = CullDistance;
		return result;
	}

	private void EnsureLodTempLists()
	{
		if (lodTempLists == null || lodTempLists.Length != lodLevels.Length)
		{
			lodTempLists = new List<PatchObject>[lodLevels.Length];
			for (int i = 0; i < lodLevels.Length; i++)
			{
				lodTempLists[i] = new List<PatchObject>();
			}
		}
	}

	private void UpdateLodDistanceSqrThresholds(Camera camera)
	{
		if (lodDistanceSqrThresholds == null || lodDistanceSqrThresholds.Length != lodLevels.Length)
		{
			lodDistanceSqrThresholds = new float[lodLevels.Length];
		}
		float num = 2f * Mathf.Tan(camera.fieldOfView * 0.5f * (MathF.PI / 180f));
		for (int i = 0; i < lodLevels.Length; i++)
		{
			float screenRelativeTransitionHeight = lodLevels[i].screenRelativeTransitionHeight;
			if (screenRelativeTransitionHeight <= 0f || num <= 0f)
			{
				lodDistanceSqrThresholds[i] = float.PositiveInfinity;
				continue;
			}
			float num2 = lodGroupSize / (screenRelativeTransitionHeight * num);
			lodDistanceSqrThresholds[i] = num2 * num2;
		}
	}

	private void RebuildAndRenderTile(Vector2Int index, PatchEntry entry, Vector3 cameraPos)
	{
		using (TileCullMarker.Auto())
		{
			if (IsTileCulled(index, entry.data, cameraPos))
			{
				ReleaseTileInstances(entry);
				entry.data.dirty = false;
				return;
			}
		}
		using (TileFrustumCullMarker.Auto())
		{
			if (!IsTileInFrustum(index, entry.data))
			{
				ReleaseTileInstances(entry);
				entry.data.dirty = false;
				return;
			}
		}
		PatchGroup data = entry.data;
		List<PatchObject> objects = data.objects;
		bool usingOffset = data.usingOffset;
		Vector3 offset = data.offset;
		using (TileClearLodListsMarker.Auto())
		{
			for (int i = 0; i < lodTempLists.Length; i++)
			{
				lodTempLists[i].Clear();
			}
		}
		using (TileAssignLodsMarker.Auto())
		{
			for (int j = 0; j < objects.Count; j++)
			{
				PatchObject item = objects.get_Item(j);
				float num = item.a;
				float num2 = item.b;
				float num3 = item.c;
				if (usingOffset)
				{
					num += offset.x;
					num2 += offset.y;
					num3 += offset.z;
				}
				int lODLevel = GetLODLevel(cameraPos, num, num2, num3);
				if (lODLevel >= 0)
				{
					lodTempLists[lODLevel].Add(item);
				}
			}
		}
		entry.data.dirty = false;
		using (TileFlushAndRenderMarker.Auto())
		{
			for (int k = 0; k < lodLevels.Length; k++)
			{
				entry.renderers[k].FlushLODInstances(lodTempLists[k]);
				entry.renderers[k].Render();
			}
		}
	}

	private static void ReleaseTileInstances(PatchEntry entry)
	{
		for (int i = 0; i < entry.renderers.Length; i++)
		{
			entry.renderers[i].ReleaseInstances();
		}
	}

	private static void RenderTile(PatchEntry entry)
	{
		for (int i = 0; i < entry.renderers.Length; i++)
		{
			entry.renderers[i].Render();
		}
	}

	private static bool IsTileCulled(Vector2Int index, PatchGroup data, Vector3 cameraPos)
	{
		if (CullDistance <= 0f)
		{
			return false;
		}
		Vector3 tileCenter = GetTileCenter(index, data);
		float num = tileCenter.x - cameraPos.x;
		float num2 = tileCenter.z - cameraPos.z;
		float num3 = CullDistance + TILE_RADIUS;
		return num * num + num2 * num2 > num3 * num3;
	}

	private int GetLODLevel(Vector3 cameraPos, float objectX, float objectY, float objectZ)
	{
		float num = objectX - cameraPos.x;
		float num2 = objectY - cameraPos.y;
		float num3 = objectZ - cameraPos.z;
		float num4 = num * num + num2 * num2 + num3 * num3;
		if (num4 < 1E-06f)
		{
			return 0;
		}
		for (int i = 0; i < lodLevels.Length; i++)
		{
			if (num4 <= lodDistanceSqrThresholds[i])
			{
				return i;
			}
		}
		return -1;
	}

	private static Vector3 GetTileCenter(Vector2Int index, PatchGroup data)
	{
		Vector3 vector = new Vector3(((float)index.x + 0.5f) * (float)Const.GRID_SIZE, 0f, ((float)index.y + 0.5f) * (float)Const.GRID_SIZE);
		if (data.usingOffset)
		{
			return vector + data.offset;
		}
		return vector;
	}

	private bool IsTileInFrustum(Vector2Int index, PatchGroup data)
	{
		Vector3 tileCenter = GetTileCenter(index, data);
		return GeometryUtility.TestPlanesAABB(bounds: new Bounds(tileCenter, new Vector3(Const.GRID_SIZE, 10000f, Const.GRID_SIZE)), planes: frustumPlanes);
	}

	public void Append(Vector2Int index, PatchGroup data)
	{
		if (rendererMap == null || lodLevels == null)
		{
			return;
		}
		if (rendererMap.ContainsKey(index))
		{
			PrefabBrushRenderer[] renderers = rendererMap.get_Item(index).renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i]?.Dispose();
			}
		}
		PrefabBrushRenderer[] array = new PrefabBrushRenderer[lodLevels.Length];
		for (int j = 0; j < lodLevels.Length; j++)
		{
			array[j] = new PrefabBrushRenderer(lodLevels[j].mesh, lodLevels[j].materials, lodLevels[j].shadowCastingMode, data);
		}
		rendererMap.set_Item(index, new PatchEntry
		{
			renderers = array,
			data = data
		});
		needsFullLodRebuild = true;
	}
}
