using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Cysharp.Text;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

[ExecuteInEditMode]
public class ItemRenderControl : MonoBehaviour
{
	public const string EDITOR_ASSET_PATH_FORMAT = "Assets/ResourcesAssets/{0}";

	private const string MESH_RUNTIME_PATH_PREFIX = "FieldItem/World/LODMeshes/";

	private const string MESH_ASSET_EXTENSION = ".asset";

	private const string MESH_RUNTIME_PATH_FORMAT = "FieldItem/World/LODMeshes/{0}.asset";

	private bool m_IsUnitControlled;

	[SerializeField]
	private bool m_SkipMeshLoad;

	[SerializeField]
	private int m_WorldItemId;

	[SerializeField]
	private List<string> m_MeshPaths = new List<string>();

	[SerializeField]
	private List<ItemRenderLODData> m_LODData = new List<ItemRenderLODData>();

	private int m_CurrentLODIndex = -1;

	private int m_NextLODIndex = -1;

	private int m_MaxLODLevel;

	private float m_MaxLossyScale = 1f;

	private List<AssetOperation> m_UsingAssetOps = new List<AssetOperation>();

	private List<AssetOperation> m_LoadingAssetOps = new List<AssetOperation>();

	private int m_LoadingAssetCount;

	private bool m_HasCompletedFirstMeshLoad;

	private Action<AssetOperation> m_OnSingleMeshLoaded;

	private float m_ChestDiagnosticDistance;

	private int m_LODLevelOffset;

	private static int s_MaxLODLevel;

	public bool SkipMeshLoad => m_SkipMeshLoad;

	private bool m_IsLoading => m_LoadingAssetCount != 0;

	public bool IsInitialMeshLoadReady
	{
		get
		{
			if (!m_HasCompletedFirstMeshLoad && Macro.USE_DYNAMIC_ITEM_RENDERER && (!m_SkipMeshLoad || !AppConfigManager.IsMobilePlatformForUI))
			{
				return m_LODData.Count == 0;
			}
			return true;
		}
	}

	private bool IsChestDiagnosticTarget
	{
		get
		{
			if (m_WorldItemId == 601020)
			{
				return Application.isPlaying;
			}
			return false;
		}
	}

	public static int MaxLODLevel => s_MaxLODLevel;

	private static event Action s_OnMaxLODLevelChange;

	private void LogChestEvent(string eventName, string detail = "")
	{
		if (IsChestDiagnosticTarget)
		{
			GetComponent<ItemModelControl>();
		}
	}

	private void OnEnable()
	{
		LogChestEvent("OnEnable");
	}

	private void OnDisable()
	{
		LogChestEvent("OnDisable");
	}

	public void Init(int worldItemId, float distance3D)
	{
		m_HasCompletedFirstMeshLoad = false;
		m_IsUnitControlled = true;
		InitIndexers();
		InitLODLevelOffset(worldItemId);
		RefreshMaxLODLevel();
		RefreshMaxLossyScale();
		m_WorldItemId = worldItemId;
		m_CurrentLODIndex = m_LODData.Count;
		m_NextLODIndex = -1;
		m_OnSingleMeshLoaded = OnSingleMeshLoaded;
		m_ChestDiagnosticDistance = distance3D;
		LogChestEvent("Init", $"platform:{Application.platform},lodCount:{m_LODData.Count},scale:{m_MaxLossyScale}");
		CheckLODChange(distance3D);
	}

	public void Dispose()
	{
		LogChestEvent("Dispose");
		ClearLoadingList();
		ClearUsingList();
		m_HasCompletedFirstMeshLoad = false;
	}

	public void CheckLODChange(float distance3D)
	{
		m_ChestDiagnosticDistance = distance3D;
		if (!Macro.USE_DYNAMIC_ITEM_RENDERER || (m_SkipMeshLoad && AppConfigManager.IsMobilePlatformForUI))
		{
			return;
		}
		int lODLevel = GetLODLevel(distance3D);
		if (IsChestDiagnosticTarget && lODLevel != m_CurrentLODIndex && lODLevel != m_NextLODIndex)
		{
			LogChestEvent("LODRequest", $"new:{lODLevel},current:{m_CurrentLODIndex},next:{m_NextLODIndex},scale:{m_MaxLossyScale}");
		}
		if (lODLevel != m_NextLODIndex)
		{
			if (m_IsLoading)
			{
				ClearLoadingList();
			}
			if (lODLevel != m_CurrentLODIndex)
			{
				m_NextLODIndex = lODLevel;
				LoadNextLODMeshes();
			}
		}
	}

	private void InitIndexers()
	{
		for (int i = 0; i < m_LODData.Count; i++)
		{
			ItemRenderLODData itemRenderLODData = m_LODData.get_Item(i);
			for (int j = 0; j < itemRenderLODData.TargetMeshes.Count; j++)
			{
				itemRenderLODData.TargetMeshes.get_Item(j).Init();
			}
		}
	}

	private void InitLODLevelOffset(int worldItemId)
	{
		m_LODLevelOffset = 0;
		if (Application.isMobilePlatform && m_LODData.Count >= 5 && ((uint)(worldItemId - 37) <= 1u || worldItemId == 17515 || (uint)(worldItemId - 551034) <= 1u))
		{
			m_LODLevelOffset = 3;
		}
	}

	private void LoadNextLODMeshes()
	{
		if (m_NextLODIndex < 0 || m_NextLODIndex > m_LODData.Count)
		{
			MJLog.LogError("ItemRenderControl, TryLoadMeshes: LOD等级越界");
			return;
		}
		if (m_NextLODIndex == m_LODData.Count)
		{
			LogChestEvent("Culled");
			SyncCurrentLODLevel();
			return;
		}
		ItemRenderLODData itemRenderLODData = m_LODData.get_Item(m_NextLODIndex);
		m_LoadingAssetCount++;
		for (int i = 0; i < itemRenderLODData.TargetMeshes.Count; i++)
		{
			ItemLODMeshIndexerBase itemLODMeshIndexerBase = itemRenderLODData.TargetMeshes.get_Item(i);
			string meshPath = GetMeshPath(itemLODMeshIndexerBase, m_NextLODIndex);
			if (IsChestDiagnosticTarget)
			{
				LogChestEvent("LoadRequest", $"lod:{m_NextLODIndex},slot:{i},node:{itemLODMeshIndexerBase.name},path:{meshPath}");
			}
			if (string.IsNullOrEmpty(meshPath))
			{
				MJLog.LogError("ItemRenderControl, TryLoadMeshes: Mesh路径获取失败: WorldItemId: {0}, LOD: {1}, NodeName: {2}", m_WorldItemId, m_NextLODIndex, itemLODMeshIndexerBase.GetGameObjectName(), ELogModule.World);
			}
			m_LoadingAssetCount++;
			AssetOperation item = AssetManager.Instance.LoadAssetAsync<Mesh>(meshPath, EAssetOperationModule.World, m_OnSingleMeshLoaded, LoadPriority.High);
			m_LoadingAssetOps.Add(item);
		}
		m_LoadingAssetCount--;
		if (m_LoadingAssetCount == 0)
		{
			OnAllMeshesLoaded();
		}
	}

	private void OnSingleMeshLoaded(AssetOperation assetOperation)
	{
		m_LoadingAssetCount--;
		if (m_LoadingAssetCount == 0)
		{
			OnAllMeshesLoaded();
		}
	}

	private void OnAllMeshesLoaded()
	{
		SyncCurrentLODLevel();
		ItemRenderLODData itemRenderLODData = m_LODData.get_Item(m_CurrentLODIndex);
		for (int i = 0; i < itemRenderLODData.TargetMeshes.Count; i++)
		{
			AssetOperation assetOperation = m_LoadingAssetOps.get_Item(i);
			if (!assetOperation.IsValid)
			{
				if (IsChestDiagnosticTarget)
				{
					LogChestEvent("InvalidLoadResult", $"lod:{m_CurrentLODIndex},slot:{i},version:{assetOperation.Version},path:{assetOperation.addressKey}");
				}
				MJLog.LogError("ItemRenderControl, OnAllMeshesLoaded: 资源加载失败: AssetOperation: {0}, GameObject: {1}, WorldItemId: {2}, LOD: {3}", assetOperation, gameObject.name, m_WorldItemId, m_CurrentLODIndex, ELogModule.World);
				continue;
			}
			ItemLODMeshIndexerBase itemLODMeshIndexerBase = itemRenderLODData.TargetMeshes.get_Item(i);
			Mesh asset = assetOperation.GetAsset<Mesh>();
			if (IsChestDiagnosticTarget)
			{
				LogChestEvent("SetMesh", string.Format("lod:{0},slot:{1},node:{2},success:{3},mesh:{4}/{5},path:{6}", m_CurrentLODIndex, i, itemLODMeshIndexerBase.name, assetOperation.Success, asset ? asset.GetInstanceID() : 0, asset ? asset.name : "null", assetOperation.addressKey));
			}
			itemLODMeshIndexerBase.SetMesh(asset);
			m_UsingAssetOps.Add(assetOperation);
		}
		m_LoadingAssetOps.Clear();
		m_HasCompletedFirstMeshLoad = true;
	}

	private void ClearLoadingList()
	{
		if (IsChestDiagnosticTarget && m_LoadingAssetOps.Count > 0)
		{
			LogChestEvent("CancelLoads", $"next:{m_NextLODIndex},results:{m_LoadingAssetOps.Count},pending:{m_LoadingAssetCount}");
		}
		for (int i = 0; i < m_LoadingAssetOps.Count; i++)
		{
			m_LoadingAssetOps.get_Item(i).Dispose();
		}
		m_LoadingAssetOps.Clear();
		m_LoadingAssetCount = 0;
		m_NextLODIndex = -1;
	}

	private void ClearUsingList()
	{
		if (m_CurrentLODIndex >= 0 && m_CurrentLODIndex < m_LODData.Count)
		{
			ItemRenderLODData itemRenderLODData = m_LODData.get_Item(m_CurrentLODIndex);
			if (IsChestDiagnosticTarget)
			{
				LogChestEvent("ClearMeshes", $"lod:{m_CurrentLODIndex},count:{itemRenderLODData.TargetMeshes.Count},next:{m_NextLODIndex}");
			}
			for (int i = 0; i < itemRenderLODData.TargetMeshes.Count; i++)
			{
				itemRenderLODData.TargetMeshes.get_Item(i).SetMesh(null);
			}
		}
		for (int j = 0; j < m_UsingAssetOps.Count; j++)
		{
			m_UsingAssetOps.get_Item(j).Dispose();
		}
		m_UsingAssetOps.Clear();
	}

	private string GetMeshPath(ItemLODMeshIndexerBase indexer, int lodLevel)
	{
		if (m_MeshPaths != null && m_MeshPaths.Count > 0)
		{
			int meshPathIndex = indexer.GetMeshPathIndex(lodLevel);
			if (meshPathIndex >= 0 && meshPathIndex < m_MeshPaths.Count)
			{
				return GetRuntimeMeshPath(m_MeshPaths.get_Item(meshPathIndex));
			}
			return string.Empty;
		}
		return indexer.GetMeshPath(lodLevel, m_WorldItemId);
	}

	private static string GetRuntimeMeshPath(string meshPath)
	{
		if (!string.IsNullOrEmpty(meshPath))
		{
			return ZString.Format("FieldItem/World/LODMeshes/{0}.asset", meshPath);
		}
		return string.Empty;
	}

	private void SyncCurrentLODLevel()
	{
		ClearUsingList();
		m_CurrentLODIndex = m_NextLODIndex;
		m_NextLODIndex = -1;
	}

	private int GetLODLevel(float distance)
	{
		for (int i = m_MaxLODLevel - m_LODLevelOffset; i < m_LODData.Count; i++)
		{
			float num = m_LODData.get_Item(i).ThresholdFactor * m_MaxLossyScale;
			if (distance < num)
			{
				return Mathf.Min(i + m_LODLevelOffset, m_LODData.Count - 1);
			}
		}
		return m_LODData.Count;
	}

	public void RefreshMaxLODLevel()
	{
		m_MaxLODLevel = ((m_LODData.Count > 0) ? (Mathf.Min(s_MaxLODLevel, m_LODData.Count - 1 - m_LODLevelOffset) + m_LODLevelOffset) : 0);
	}

	private void RefreshMaxLossyScale()
	{
		Vector3 lossyScale = transform.lossyScale;
		m_MaxLossyScale = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Max(Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z)));
	}

	public static void GMSetMaxLODLevel(int level)
	{
		s_MaxLODLevel = Mathf.Max(level, 0);
		s_OnMaxLODLevelChange?.Invoke();
	}

	public static void RegisterOnMaxLODLevelChanged(Action callback)
	{
		s_OnMaxLODLevelChange += callback;
	}

	public static void DeregisterOnMaxLODLevelChanged(Action callback)
	{
		s_OnMaxLODLevelChange -= callback;
	}
}
