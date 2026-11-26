using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.STP;

public class STPManager : BasePlay
{
	private LruGameObjectPool<STPBehavior> m_BehaviorPool = new LruGameObjectPool<STPBehavior>();

	private Dictionary<int, STPUnit> m_ID2STPUnitDict = new Dictionary<int, STPUnit>();

	private GameObject m_STPPrefab;

	private Dictionary<string, string> m_SpecialIdleMap = new Dictionary<string, string>();

	private Dictionary<string, string> m_STPAnimatorTransitionMap = new Dictionary<string, string>();

	public const string STP_ANIMATOR_NAME = "act_world_npc_template_01";

	private AzurPlayCommonDegradeItem m_degradeItem;

	public LruGameObjectPool<STPBehavior> BehaviorPool => m_BehaviorPool;

	public void GetFilterSTPObjects(GameplayTag filterTag, List<STPUnit> result)
	{
		foreach (STPUnit value in m_ID2STPUnitDict.Values)
		{
			if (value.HasTag(filterTag))
			{
				result.Add(value);
			}
		}
	}

	public void GetFilterSTPObjects(IReadOnlyList<int> commonTagList, List<STPUnit> result)
	{
		foreach (STPUnit value in m_ID2STPUnitDict.Values)
		{
			if (commonTagList.Contains(value.Config.commonTag))
			{
				result.Add(value);
			}
		}
	}

	public void GetBornSTPObjects(List<STPUnit> result)
	{
		foreach (STPUnit value in m_ID2STPUnitDict.Values)
		{
			if (value.Config.isBorn > 0)
			{
				result.Add(value);
			}
		}
	}

	public STPUnit FindNpcRelatedStp(int guid, int mapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(guid, mapId);
		List<STPUnit> list = AzurCollectionPool<List<STPUnit>, STPUnit>.Get();
		list.Clear();
		GetBornSTPObjects(list);
		STPUnit result = null;
		foreach (STPUnit item in list)
		{
			foreach (int getCommonTag in data.GetCommonTagList)
			{
				if (getCommonTag == item.Config.commonTag && item.IsActive)
				{
					result = item;
					break;
				}
			}
		}
		list.Clear();
		AzurCollectionPool<List<STPUnit>, STPUnit>.Release(list);
		return result;
	}

	public void LoadSceneSTP(int sceneID)
	{
		UnloadAllSTP();
		IReadOnlyList<int> mapSTP = TDWorldStpTable.GetMapSTP(sceneID);
		if (mapSTP != null)
		{
			for (int i = 0; i < mapSTP.Count; i++)
			{
				int num = mapSTP.get_Item(i);
				STPUnit sTPUnit = AzurWorld.unitMatrix.ProduceAzurUnit<STPUnit>();
				sTPUnit.Create(VarList.Get() < num);
				m_ID2STPUnitDict.set_Item(num, sTPUnit);
			}
		}
	}

	public void UnloadAllSTP()
	{
		foreach (STPUnit value in m_ID2STPUnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_ID2STPUnitDict.Clear();
	}

	public STPUnit GetSTPUnit(int stpID)
	{
		if (!m_ID2STPUnitDict.TryGetValue(stpID, out var value))
		{
			return null;
		}
		return value;
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		if (!m_STPPrefab)
		{
			m_STPPrefab = new GameObject("STPTemplete");
			AzurWorld.Instance.SetGameObjectAttachToNode(m_STPPrefab, "[Node-STPNode]");
		}
		m_BehaviorPool.Init(m_STPPrefab, AzurWorld.Instance.GetWorldNode("[Node-Preparing]"), PoolConst.LruStrategy.SlowReact);
		LoadSpecialIdleConfig();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		foreach (STPUnit value in m_ID2STPUnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_ID2STPUnitDict.Clear();
		m_BehaviorPool.Dispose();
		Object.Destroy(m_STPPrefab);
		m_STPPrefab = null;
		ClearSpecialIdleConfig();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		base.OnUpdate(deltaTime);
		foreach (STPUnit value in m_ID2STPUnitDict.Values)
		{
			value.Update(deltaTime);
		}
	}

	private void LoadSpecialIdleConfig()
	{
		string sTPAnimatorExportRuntimeDataPath = STPUtil.GetSTPAnimatorExportRuntimeDataPath("act_world_npc_template_01");
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<STPAnimatorExportData>(sTPAnimatorExportRuntimeDataPath, EAssetOperationModule.World);
		if (!assetOperation.IsValid)
		{
			MJLog.LogError("STPManager", ZString.Format("没有找到{0}", sTPAnimatorExportRuntimeDataPath));
			return;
		}
		STPAnimatorExportData asset = assetOperation.GetAsset<STPAnimatorExportData>();
		foreach (STPSpecialIdleGroupData specialIdleGroup in asset.specialIdleGroupList)
		{
			foreach (string animationName in specialIdleGroup.animationNames)
			{
				m_SpecialIdleMap.set_Item(animationName, specialIdleGroup.idleName);
			}
			m_SpecialIdleMap.set_Item(specialIdleGroup.idleName, specialIdleGroup.idleName);
		}
		m_STPAnimatorTransitionMap.Clear();
		foreach (KeyValuePair<string, string> item in asset.stateTransitionInfo)
		{
			m_STPAnimatorTransitionMap.set_Item(item.Key, item.Value);
		}
		assetOperation.Dispose();
	}

	private void ClearSpecialIdleConfig()
	{
		m_SpecialIdleMap.Clear();
	}

	public bool TryGetSpecialIdleAnimName(string animName, out string idleAnimName)
	{
		return m_SpecialIdleMap.TryGetValue(animName, out idleAnimName);
	}

	public bool TryGetSpecialIdleInAnimName(string animName, out string idleAnimName)
	{
		if (!m_SpecialIdleMap.TryGetValue(animName, out idleAnimName))
		{
			return false;
		}
		idleAnimName = ZString.Format("{0}_in", idleAnimName);
		return true;
	}

	public bool TryGetSpecialIdleOutAnimName(string animName, out string idleAnimName)
	{
		if (!m_SpecialIdleMap.TryGetValue(animName, out idleAnimName))
		{
			return false;
		}
		idleAnimName = ZString.Format("{0}_out", idleAnimName);
		return true;
	}

	public bool TryGetNextStateName(string animStateName, out string nextStateName)
	{
		return m_STPAnimatorTransitionMap.TryGetValue(animStateName, out nextStateName);
	}

	public bool IsTagRelatedSTPSimplifiable(int mapId, int stpTag, out Vector3 stpPos, out int stpID)
	{
		stpPos = Vector3.negativeInfinity;
		stpID = 0;
		IReadOnlyList<int> tagRelatedSTP = TDWorldStpTable.GetTagRelatedSTP(mapId, stpTag);
		if (tagRelatedSTP == null || tagRelatedSTP.Count != 1)
		{
			return false;
		}
		TDWorldStp data = TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetData(tagRelatedSTP.get_Item(0));
		if (data.STPCondtionData != null)
		{
			return false;
		}
		stpPos = data.Position;
		stpID = data.id;
		return true;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("STPManager.OnUpdate", Macro.EWorldDegradeSlot.STPManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
