using System;
using System.Collections.Generic;
using System.Reflection;
using AzurEngine.Internal.BRG;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

public class BrgDebugRenderer
{
	public BrgDataMgr brgData;

	public BrgDispatcher_FillAll brg;

	public BrgDebugAssetDatas assetDatas;

	public BrgDebugBakedDatas bakedDatas;

	public BrgDebugRuntimeDatas runtimeDatas;

	public BrgAoiDatas aoiDatas;

	public BrgDebugAssetLoader assetLoader;

	private Dictionary<int, GameObject> instObjMap = new Dictionary<int, GameObject>();

	private List<NativeList<int>> filters = new List<NativeList<int>>();

	private static bool CheckNull(UnityEngine.Object obj, string info)
	{
		if (null == obj)
		{
			Debug.LogError(info);
			return false;
		}
		return true;
	}

	public static MeshRenderer AddRenderer(GameObject rootGobj, Material mat, Mesh mesh, RangeFilter rangeFilter, int subMeshIndex)
	{
		GameObject gameObject = new GameObject("", typeof(MeshRenderer), typeof(MeshFilter));
		CheckNull(rootGobj, "root");
		CheckNull(gameObject, "gobj");
		CheckNull(mat, "mat");
		CheckNull(mesh, "mesh");
		gameObject.name = ((null == mesh) ? "null" : mesh.name);
		gameObject.transform.SetParent(rootGobj.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (!CheckNull(meshRenderer, "MeshRenderer"))
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		int num = ((null == mesh) ? 1 : mesh.subMeshCount);
		if (num == 1)
		{
			meshRenderer.sharedMaterial = mat;
		}
		else
		{
			Material[] array = new Material[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = ((i == subMeshIndex) ? mat : null);
			}
			meshRenderer.sharedMaterials = array;
		}
		if (null != mesh && subMeshIndex >= num)
		{
			Debug.LogError($"材质{mat.name}下标{subMeshIndex} 与 {mesh.name} submesh数量{subMeshIndex} 不匹配", rootGobj);
		}
		meshRenderer.motionVectorGenerationMode = rangeFilter.GetMotionMode();
		meshRenderer.receiveShadows = rangeFilter.GetReceiveShadows();
		meshRenderer.renderingLayerMask = (uint)rangeFilter.renderingLayerMask;
		meshRenderer.shadowCastingMode = rangeFilter.GetShadowCastingMode();
		meshRenderer.staticShadowCaster = rangeFilter.GetStaticShadowCaster();
		MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
		if (!CheckNull(meshFilter, "MeshFilter"))
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		meshFilter.sharedMesh = mesh;
		return meshRenderer;
	}

	public static void CopyProperties(object src, object dst, BindingFlags srcFlags = BindingFlags.Instance | BindingFlags.NonPublic, BindingFlags dstFlags = BindingFlags.Instance | BindingFlags.Public)
	{
		Type type = src.GetType();
		FieldInfo[] fields = dst.GetType().GetFields(dstFlags);
		foreach (FieldInfo fieldInfo in fields)
		{
			FieldInfo field = type.GetField(fieldInfo.Name, srcFlags);
			if (!(null == field))
			{
				if (fieldInfo.FieldType != field.FieldType)
				{
					Debug.LogError($"{fieldInfo.Name} {fieldInfo.FieldType} type mismatch or is null");
				}
				else
				{
					fieldInfo.SetValue(dst, field.GetValue(src));
				}
			}
		}
	}

	public static void ApplyMatrixToTransform(Matrix4x4 m, Transform t)
	{
		Vector3 position = m.GetColumn(3);
		t.position = position;
		Vector3 lhs = m.GetColumn(0);
		Vector3 vector = m.GetColumn(1);
		Vector3 vector2 = m.GetColumn(2);
		float num = lhs.magnitude;
		float magnitude = vector.magnitude;
		float magnitude2 = vector2.magnitude;
		if (Vector3.Dot(Vector3.Cross(lhs, vector), vector2) < 0f)
		{
			num = 0f - num;
		}
		t.localScale = new Vector3(num, magnitude, magnitude2);
		Quaternion rotation = Quaternion.LookRotation(vector2 / magnitude2, vector / magnitude);
		t.rotation = rotation;
	}

	public bool TryGetTile(RuntimeTileBaseInfo runtimeTile, out Tile tile)
	{
		TileBaseInfo key = new TileBaseInfo
		{
			levelId = runtimeTile.levelId,
			xIndex = runtimeTile.xIndex,
			zIndex = runtimeTile.zIndex
		};
		if (!bakedDatas.tileCoordDict.TryGetValue(key, out var item))
		{
			tile = default;
			return false;
		}
		tile = bakedDatas.tileArr.get_Item(item);
		return true;
	}

	public void Init()
	{
		GetBrg();
		if (brg != null && assetLoader == null)
		{
			assetLoader = new BrgDebugAssetLoader();
		}
	}

	public void Clear(bool includeAsset = false)
	{
		if (includeAsset && assetLoader != null)
		{
			assetLoader.Clear();
		}
		foreach (KeyValuePair<int, GameObject> item in instObjMap)
		{
			UnityEngine.Object.DestroyImmediate(item.Value, allowDestroyingAssets: false);
		}
		instObjMap.Clear();
	}

	public bool IsValid()
	{
		if (brg == null)
		{
			Init();
		}
		return brg != null;
	}

	public void GetBrg()
	{
		BrgManager brgManager = Singleton<BrgManager>.Get();
		FieldInfo field = brgManager.GetType().GetField("_brgDispatcher", BindingFlags.Instance | BindingFlags.NonPublic);
		if (null == field)
		{
			Debug.LogError("Can not get field: _brgDispatcher");
			return;
		}
		brg = (BrgDispatcher_FillAll)field.GetValue(brgManager);
		if (brg == null)
		{
			Debug.LogError("Can not get BrgDispatcher_FillAll");
			return;
		}
		brgData = BrgDataMgr.Get();
		assetDatas = new BrgDebugAssetDatas();
		bakedDatas = new BrgDebugBakedDatas();
		runtimeDatas = new BrgDebugRuntimeDatas();
		aoiDatas = new BrgAoiDatas();
		CopyProperties(Singleton<AssetsLoader>.Get(), assetDatas);
		CopyProperties(brgData, bakedDatas, BindingFlags.Instance | BindingFlags.Public);
	}

	private Material GetMaterial(int materialId)
	{
		if (assetDatas._runMode == RunMode.DebugWithAssets)
		{
			return Singleton<AssetsLoader>.Get().GetMat(materialId).Item2;
		}
		if (assetDatas._runMode == RunMode.DebugWithAssetsPath || assetDatas._isEditorTestMode)
		{
			return assetLoader.GetResource<Material>(assetDatas._assetInfos.mats.get_Item(materialId));
		}
		return assetLoader.GetResource<Material>(assetDatas._assetInfosSoData.mats[materialId]);
	}

	private Mesh GetMesh(int meshId)
	{
		if (assetDatas._runMode == RunMode.DebugWithAssets)
		{
			return Singleton<AssetsLoader>.Get().GetMesh(meshId).Item2;
		}
		if (assetDatas._runMode == RunMode.DebugWithAssetsPath || assetDatas._isEditorTestMode)
		{
			return assetLoader.GetResource<Mesh>(assetDatas._assetInfos.meshes.get_Item(meshId));
		}
		return assetLoader.GetResource<Mesh>(assetDatas._assetInfosSoData.meshes[meshId]);
	}

	public void SyncRuntimeDatas()
	{
		CopyProperties(brg, runtimeDatas);
	}

	public void SyncAoiDatas()
	{
		CopyProperties(brg, aoiDatas);
	}

	public void InstObjToGobj(int objIndex, Transform parentNode)
	{
		InstObjCulling instObjCulling = bakedDatas.instObjSoA.culling.get_Item(objIndex);
		InstObjLod instObjLod = bakedDatas.instObjSoA.lod.get_Item(objIndex);
		InstObjMeta instObjMeta = bakedDatas.instObjSoA.meta.get_Item(objIndex);
		InstObjTransform instObjTransform = bakedDatas.instObjSoA.transform.get_Item(objIndex);
		InstObj instObj = new InstObj
		{
			trs = instObjTransform.trs,
			lodSrths = instObjLod.lodSrths,
			aabb = instObjCulling.aabb,
			objScreenSize = instObjMeta.objScreenSize,
			objIndex = instObjMeta.objIndex,
			lodDataIdsStartIndex = instObjLod.lodDataIdsStartIndex,
			rangeFilterIndex = instObjMeta.rangeFilterIndex,
			shadowRangeFilterIndex = instObjMeta.shadowRangeFilterIndex,
			lodDataCount = instObjLod.lodDataCount,
			subRendererCount = instObjMeta.subRendererCount,
			lod0SubRendererCount = instObjMeta.lod0SubRendererCount,
			hlodType = instObjMeta.hlodType,
			shadowProxyStartIndex = instObjMeta.shadowProxyStartIndex,
			shadowProxyCount = instObjMeta.shadowProxyCount,
			areaScale = instObjMeta.areaScale
		};
		InstObjToGobj(instObj, parentNode);
	}

	public void InstObjToGobj(InstObj instObj, Transform parentNode)
	{
		if (instObjMap.ContainsKey(instObj.objIndex))
		{
			return;
		}
		GameObject gameObject = new GameObject(instObj.objIndex.ToString(), typeof(LODGroup));
		gameObject.transform.SetParent(parentNode, worldPositionStays: false);
		ApplyMatrixToTransform(instObj.trs.ToMatrix4x4(), gameObject.transform);
		instObjMap.set_Item(instObj.objIndex, gameObject);
		if (instObj.shadowProxyCount > 0 && bakedDatas.shadowProxyList.IsCreated && bakedDatas.shadowProxyIndexer.IsCreated)
		{
			int index = bakedDatas.rangeFilterIndexer.get_Item(instObj.shadowRangeFilterIndex);
			RangeFilter rangeFilter = bakedDatas.rangeFilterList.get_Item(index);
			GameObject gameObject2 = new GameObject((instObj.lodDataCount <= 0) ? "[ShadowProxy-Cluster]" : "[ShadowProxy-Child]");
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			for (int i = 0; i < instObj.shadowProxyCount; i++)
			{
				int num = instObj.shadowProxyStartIndex + i;
				if ((uint)num < (uint)bakedDatas.shadowProxyIndexer.Length)
				{
					int num2 = bakedDatas.shadowProxyIndexer.get_Item(num);
					if ((uint)num2 < (uint)bakedDatas.shadowProxyList.Length)
					{
						SubRendererData subRendererData = bakedDatas.shadowProxyList.get_Item(num2);
						Material material = null;
						Mesh mesh = null;
						material = GetMaterial(subRendererData.matIndex);
						mesh = GetMesh(subRendererData.meshId);
						AddRenderer(gameObject2, material, mesh, rangeFilter, subRendererData.subeMeshIndex);
					}
				}
			}
		}
		if (instObj.lodDataCount <= 0)
		{
			return;
		}
		int index2 = bakedDatas.rangeFilterIndexer.get_Item(instObj.rangeFilterIndex);
		RangeFilter rangeFilter2 = bakedDatas.rangeFilterList.get_Item(index2);
		LODGroup component = gameObject.GetComponent<LODGroup>();
		component.size = instObj.objScreenSize;
		LOD[] array = new LOD[instObj.lodDataCount];
		for (int j = instObj.lodDataIdsStartIndex; j < instObj.lodDataIdsStartIndex + instObj.lodDataCount; j++)
		{
			int index3 = bakedDatas.lodDataIndexer.get_Item(j);
			LodData lodData = bakedDatas.lodDataList.get_Item(index3);
			if (lodData.rendererCount <= 0)
			{
				continue;
			}
			int num3 = j - instObj.lodDataIdsStartIndex;
			LOD lOD = array[num3];
			lOD.renderers = new Renderer[lodData.rendererCount];
			if (num3 < 3)
			{
				lOD.screenRelativeTransitionHeight = instObj.lodSrths.c0.get_Item(num3);
			}
			else
			{
				int index4 = Mathf.Min(num3 - 3, 2);
				lOD.screenRelativeTransitionHeight = instObj.lodSrths.c1.get_Item(index4);
			}
			for (int k = 0; k < lodData.rendererCount; k++)
			{
				long num4 = lodData.rendererIdsStartIndex + k;
				int index5 = bakedDatas.subRendererDataIndexer.get_Item((int)num4);
				SubRendererData subRendererData2 = bakedDatas.subRendererDataList.get_Item(index5);
				Material material2 = null;
				Mesh mesh2 = null;
				material2 = GetMaterial(subRendererData2.matIndex);
				mesh2 = GetMesh(subRendererData2.meshId);
				lOD.renderers[k] = AddRenderer(gameObject, material2, mesh2, rangeFilter2, subRendererData2.subeMeshIndex);
				if (instObj.shadowProxyCount > 0)
				{
					lOD.renderers[k].shadowCastingMode = ShadowCastingMode.Off;
				}
			}
			array[j - instObj.lodDataIdsStartIndex] = lOD;
		}
		float num5 = 1.1f;
		for (int l = 0; l < array.Length; l++)
		{
			if (array[l].screenRelativeTransitionHeight >= num5)
			{
				Debug.LogError($"Lod参数错误: {instObj.objIndex} lod {l} screenRelativeTransitionHeight invalid! Cur: {array[l].screenRelativeTransitionHeight} Pre: {num5}", gameObject);
			}
			num5 = array[l].screenRelativeTransitionHeight;
		}
		component.SetLODs(array);
	}

	public bool AoiToGobj(AoiInstObj aoiInstObj, AoiPrototype aoiPrototype, Transform parentNode)
	{
		if (aoiInstObj.aoiObjId < 0)
		{
			return false;
		}
		InstObj instObj = aoiPrototype.instObj;
		if (instObj.lodDataCount <= 0)
		{
			return false;
		}
		GameObject gameObject = new GameObject(aoiInstObj.aoiObjId.ToString(), typeof(LODGroup));
		gameObject.transform.SetParent(parentNode, worldPositionStays: false);
		ApplyMatrixToTransform(aoiInstObj.trs.ToMatrix4x4(), gameObject.transform);
		RangeFilter rangeFilter = aoiDatas._aoiRangeFilterList.get_Item(instObj.rangeFilterIndex);
		LODGroup component = gameObject.GetComponent<LODGroup>();
		component.size = instObj.objScreenSize;
		LOD[] array = new LOD[instObj.lodDataCount];
		bool flag = false;
		for (int i = instObj.lodDataIdsStartIndex; i < instObj.lodDataIdsStartIndex + instObj.lodDataCount; i++)
		{
			LodData lodData = aoiDatas._aoiLods.get_Item(i);
			if (lodData.rendererCount <= 0)
			{
				continue;
			}
			int num = i - instObj.lodDataIdsStartIndex;
			LOD lOD = array[num];
			List<Renderer> list = new List<Renderer>(lodData.rendererCount);
			if (num < 3)
			{
				lOD.screenRelativeTransitionHeight = instObj.lodSrths.c0.get_Item(num);
			}
			else
			{
				int index = Mathf.Min(num - 3, 2);
				lOD.screenRelativeTransitionHeight = instObj.lodSrths.c1.get_Item(index);
			}
			for (int j = 0; j < lodData.rendererCount; j++)
			{
				int index2 = (int)lodData.rendererIdsStartIndex + j;
				RendererData rendererData = aoiDatas._aoiRenderers.get_Item(index2);
				for (int k = 0; k < rendererData.subRendererCount; k++)
				{
					int index3 = (int)rendererData.subRendererIdsStartIndex + k;
					SubRendererData subRendererData = aoiDatas._aoiSubRendererDatas.get_Item(index3);
					(bool, Material) aoiMat = Singleton<AssetsLoader>.Get().GetAoiMat(subRendererData.matIndex);
					(bool, Mesh) aoiMesh = Singleton<AssetsLoader>.Get().GetAoiMesh(subRendererData.meshId);
					if (aoiMat.Item1 && aoiMesh.Item1 && !(aoiMat.Item2 == null) && !(aoiMesh.Item2 == null))
					{
						list.Add(AddRenderer(gameObject, aoiMat.Item2, aoiMesh.Item2, rangeFilter, subRendererData.subeMeshIndex));
					}
				}
			}
			if (list.Count > 0)
			{
				flag = true;
			}
			lOD.renderers = list.ToArray();
			array[num] = lOD;
		}
		if (!flag)
		{
			UnityEngine.Object.DestroyImmediate(gameObject, allowDestroyingAssets: false);
			return false;
		}
		component.SetLODs(array);
		return true;
	}

	public void AddFilter(NativeList<int> filter)
	{
		if (!filters.Contains(filter))
		{
			filters.Add(filter);
		}
	}

	public bool RemoveFilter(NativeList<int> filter)
	{
		if (filters.Contains(filter))
		{
			filters.Remove(filter);
			return true;
		}
		return false;
	}

	public void ClearFilter()
	{
		filters.Clear();
		foreach (KeyValuePair<int, GameObject> item in instObjMap)
		{
			item.Value.SetActive(value: true);
		}
	}

	public void UpdateFilter()
	{
		foreach (KeyValuePair<int, GameObject> item in instObjMap)
		{
			bool active = true;
			foreach (NativeList<int> filter in filters)
			{
				if (filter.Length <= 0 || !filter.Contains(item.Key))
				{
					active = false;
					break;
				}
			}
			item.Value.SetActive(active);
		}
	}
}
