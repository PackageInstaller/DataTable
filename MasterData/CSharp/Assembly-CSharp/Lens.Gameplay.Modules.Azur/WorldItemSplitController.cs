using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSplitController : MonoBehaviour
{
	public List<WorldItemSplitComponentInfo> m_WorldItemSplitInfoList = new List<WorldItemSplitComponentInfo>();

	private Dictionary<string, Transform> m_WorldItemSplitInfoDict = new Dictionary<string, Transform>();

	private List<WorldItemSplitTableInfo> m_CommonSplitTableInfoList = new List<WorldItemSplitTableInfo>();

	private List<WorldItemSplitTableInfo> m_EffectSplitTableInfoList = new List<WorldItemSplitTableInfo>();

	private Dictionary<string, SkinnedMeshRenderer> m_LodSkinnedMeshDict = new Dictionary<string, SkinnedMeshRenderer>();

	private Dictionary<string, MeshFilter> m_LodFilterMeshDict = new Dictionary<string, MeshFilter>();

	private readonly Dictionary<string, Transform[]> m_CachedBonesDict = new Dictionary<string, Transform[]>();

	private Dictionary<int, Dictionary<AssetOperation, WorldItemSplitTableInfo>> m_CommonMeshHandleDict = new Dictionary<int, Dictionary<AssetOperation, WorldItemSplitTableInfo>>();

	private Dictionary<string, EffectPool.EffectHandleRef> m_EffectLoadHandleDict = new Dictionary<string, EffectPool.EffectHandleRef>();

	private int m_LastLodIndex;

	private int m_CurLodIndex;

	private bool m_CurVisibleState = true;

	private EntityHandle m_EntityHandle;

	private WorldItemEntity m_WorldItemEntity => m_EntityHandle?.GetEntity<WorldItemEntity>();

	public void Init(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
		if (m_WorldItemEntity.IsValid() && m_WorldItemSplitInfoList.Count != 0)
		{
			InitWorldItemSplitComponentInfo();
			if (InitWorldItemSplitTableData())
			{
				m_CurLodIndex = (int)m_WorldItemEntity.worldData.aoiLevel;
				m_LastLodIndex = m_CurLodIndex;
				DynamicLoadAsset();
			}
		}
	}

	public void OnRefreshAOILevel()
	{
		if (!m_CurVisibleState)
		{
			RemoveLoadAsset();
		}
		else if (CheckUpdateWorldItemAoi())
		{
			DynamicLoadAsset();
		}
	}

	public void Reset()
	{
		m_WorldItemSplitInfoDict.Clear();
		m_CommonSplitTableInfoList.Clear();
		m_EffectSplitTableInfoList.Clear();
		m_LodSkinnedMeshDict.Clear();
		m_LodFilterMeshDict.Clear();
		m_CurVisibleState = true;
		RemoveLoadAsset();
		m_WorldItemEntity.SetOnActiveObjCallback(null);
		m_EntityHandle = null;
	}

	public void SetDynamicEffectVisiable(bool show)
	{
		if (show)
		{
			LoadLodEffect();
		}
		else
		{
			RemoveLodEffect();
		}
	}

	private bool CheckUpdateWorldItemAoi()
	{
		EAOILevel aoiLevel = m_WorldItemEntity.worldData.aoiLevel;
		if (aoiLevel < EAOILevel.Level_0 || aoiLevel > EAOILevel.Level_1)
		{
			return false;
		}
		int num = (int)aoiLevel;
		if (num == m_CurLodIndex)
		{
			return false;
		}
		m_LastLodIndex = m_CurLodIndex;
		m_CurLodIndex = num;
		return true;
	}

	private void OnChangeActiveObj(bool show)
	{
		m_CurVisibleState = show;
		if (show)
		{
			CheckUpdateWorldItemAoi();
			DynamicLoadAsset();
		}
		else
		{
			RemoveLoadAsset();
		}
	}

	private bool InitWorldItemSplitTableData()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_WorldItemEntity.worldData.spawnerId);
		if (data == null)
		{
			return false;
		}
		TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
		if (data2 == null || data2.splitTypeList.Count == 0)
		{
			return false;
		}
		m_CommonSplitTableInfoList.Clear();
		m_EffectSplitTableInfoList.Clear();
		m_LodSkinnedMeshDict.Clear();
		m_LodFilterMeshDict.Clear();
		Dictionary<string, string> assetPathDict = data2.GetAssetPathDict();
		List<string> transToHashList = data2.GetTransToHashList();
		List<int> lodIndexList = data2.GetLodIndexList();
		List<int> splitTypeList = data2.GetSplitTypeList();
		foreach (WorldItemSplitComponentInfo worldItemSplitInfo in m_WorldItemSplitInfoList)
		{
			int index = transToHashList.IndexOf(worldItemSplitInfo.rootToHash);
			WorldItemSplitTableInfo worldItemSplitTableInfo = new WorldItemSplitTableInfo
			{
				transToHash = transToHashList.get_Item(index),
				lodIndex = lodIndexList.get_Item(index),
				splitType = (WorldItemLoadAssetType)splitTypeList.get_Item(index)
			};
			assetPathDict.TryGetValue(worldItemSplitTableInfo.transToHash, out worldItemSplitTableInfo.resPath);
			switch (worldItemSplitTableInfo.splitType)
			{
			case WorldItemLoadAssetType.Mesh:
				HandleLodMeshInfo(worldItemSplitTableInfo);
				break;
			case WorldItemLoadAssetType.EffectPrefab:
				m_EffectSplitTableInfoList.Add(worldItemSplitTableInfo);
				break;
			}
		}
		return true;
	}

	private void InitWorldItemSplitComponentInfo()
	{
		m_WorldItemSplitInfoDict.Clear();
		foreach (WorldItemSplitComponentInfo worldItemSplitInfo in m_WorldItemSplitInfoList)
		{
			m_WorldItemSplitInfoDict.Add(worldItemSplitInfo.rootToHash, worldItemSplitInfo.contactPointTrans);
		}
	}

	private void HandleLodMeshInfo(WorldItemSplitTableInfo worldItemSplitTableInfo)
	{
		string transToHash = worldItemSplitTableInfo.transToHash;
		if (m_WorldItemSplitInfoDict.TryGetValue(transToHash, out var value) && value != null)
		{
			MeshFilter component2;
			if (value.TryGetComponent<SkinnedMeshRenderer>(out var component))
			{
				m_LodSkinnedMeshDict.Add(transToHash, component);
			}
			else if (value.TryGetComponent<MeshFilter>(out component2))
			{
				m_LodFilterMeshDict.Add(transToHash, component2);
			}
		}
		m_CommonSplitTableInfoList.Add(worldItemSplitTableInfo);
	}

	private void DynamicLoadAsset()
	{
		LoadLodMeshAsset();
		LoadLodEffect();
	}

	private void RemoveLoadAsset()
	{
		RemoveCommonMeshAsset();
		RemoveLodEffect();
	}

	private void SetLodRendererMesh(WorldItemSplitTableInfo worldItemMeshLoadInfo, Mesh mesh, bool isAutoRemove = false)
	{
		string transToHash = worldItemMeshLoadInfo.transToHash;
		MeshFilter value2;
		if (m_LodSkinnedMeshDict.TryGetValue(transToHash, out var value))
		{
			value.sharedMesh = mesh;
		}
		else if (m_LodFilterMeshDict.TryGetValue(transToHash, out value2))
		{
			value2.sharedMesh = mesh;
		}
		if (isAutoRemove)
		{
			RemoveLastCommonMeshAsset();
		}
	}

	private void LoadLodMeshAsset()
	{
		foreach (WorldItemSplitTableInfo worldItemMeshLoadInfo in m_CommonSplitTableInfoList)
		{
			if (worldItemMeshLoadInfo.lodIndex != m_CurLodIndex)
			{
				continue;
			}
			AssetOperation key = AssetManager.Instance.LoadAssetAsync<Mesh>(worldItemMeshLoadInfo.resPath, EAssetOperationModule.World, (AssetOperation handle) =>
			{
				if (handle.Success)
				{
					SetLodRendererMesh(worldItemMeshLoadInfo, handle.GetAsset<Mesh>(), isAutoRemove: true);
				}
			});
			m_CommonMeshHandleDict.TryGetValue(m_CurLodIndex, out var value);
			if (value == null)
			{
				value = new Dictionary<AssetOperation, WorldItemSplitTableInfo>();
				m_CommonMeshHandleDict.set_Item(m_CurLodIndex, value);
			}
			value.Add(key, worldItemMeshLoadInfo);
		}
	}

	private void RemoveLastCommonMeshAsset()
	{
		if (m_LastLodIndex == m_CurLodIndex)
		{
			return;
		}
		m_CommonMeshHandleDict.TryGetValue(m_LastLodIndex, out var value);
		if (value == null)
		{
			return;
		}
		m_CommonMeshHandleDict.TryGetValue(m_CurLodIndex, out var value2);
		if (value2 == null || value.Count != value2.Count)
		{
			return;
		}
		foreach (KeyValuePair<AssetOperation, WorldItemSplitTableInfo> item in value)
		{
			SetLodRendererMesh(item.Value, null);
			item.Key.Dispose();
		}
		m_CommonMeshHandleDict.set_Item(m_LastLodIndex, (Dictionary<AssetOperation, WorldItemSplitTableInfo>)null);
	}

	private void RemoveCommonMeshAsset()
	{
		if (m_CommonMeshHandleDict.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<AssetOperation, WorldItemSplitTableInfo>> item in m_CommonMeshHandleDict)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<AssetOperation, WorldItemSplitTableInfo> item2 in item.Value)
			{
				SetLodRendererMesh(item2.Value, null);
				item2.Key.Dispose();
			}
		}
		m_CommonMeshHandleDict.Clear();
	}

	private void LoadLodEffect()
	{
		if (m_EffectSplitTableInfoList.Count == 0)
		{
			return;
		}
		foreach (WorldItemSplitTableInfo effectSplitTableInfo in m_EffectSplitTableInfoList)
		{
			if (!m_WorldItemSplitInfoDict.TryGetValue(effectSplitTableInfo.transToHash, out var trans))
			{
				continue;
			}
			bool flag = m_EffectLoadHandleDict.TryGetValue(effectSplitTableInfo.transToHash, out var _);
			if (effectSplitTableInfo.lodIndex >= m_CurLodIndex)
			{
				if (!flag)
				{
					EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(effectSplitTableInfo.resPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effectGo, EffectPool.EffectHandleRef effectRef) =>
					{
						effectGo.transform.SetParent(trans);
						effectGo.transform.localPosition = Vector3.zero;
						effectGo.transform.localRotation = Quaternion.identity;
						effectGo.Play();
					}, Macro.EffectIgnoreFlag.IgnoreEffectBlockWorldItem);
					m_EffectLoadHandleDict.Add(effectSplitTableInfo.transToHash, effectHandleRef);
				}
			}
			else if (flag)
			{
				RemoveLodEffect(effectSplitTableInfo.transToHash);
			}
		}
	}

	private void RemoveLodEffect(string transToHash = null)
	{
		if (m_EffectLoadHandleDict.Count == 0)
		{
			return;
		}
		if (transToHash != null)
		{
			if (m_EffectLoadHandleDict.TryGetValue(transToHash, out var value))
			{
				EffectManager.FreeEffectHandleRef(value, -1);
				m_EffectLoadHandleDict.Remove(transToHash);
			}
			return;
		}
		foreach (KeyValuePair<string, EffectPool.EffectHandleRef> item in m_EffectLoadHandleDict)
		{
			EffectManager.FreeEffectHandleRef(item.Value, -1);
		}
		m_EffectLoadHandleDict.Clear();
	}
}
