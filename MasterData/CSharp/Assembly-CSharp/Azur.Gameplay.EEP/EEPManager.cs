using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPManager : BasePlay
{
	private class EEPProgressCallbackData
	{
		public int callbackId;

		public uint uniqueId;

		public Action<uint> callback;
	}

	private const float REFRESH_INTERVAL = 10f;

	private int m_TimerId;

	private uint m_IdRecord;

	private LruGameObjectPool<EEPBehavior> m_BehaviorPool = new LruGameObjectPool<EEPBehavior>();

	private GameObject m_EEPPrefab;

	private Dictionary<int, EEPUnit> m_ID2UnitDict = new Dictionary<int, EEPUnit>();

	private Dictionary<uint, EEPUnit> m_DynamicID2UnitDict = new Dictionary<uint, EEPUnit>();

	private List<EEPProgressCallbackData> m_ProgressCallbacks = new List<EEPProgressCallbackData>();

	private Dictionary<uint, int> m_PendingEEPProgressDict = new Dictionary<uint, int>();

	private int m_ProgressCallbackIdCounter = 1;

	private AzurPlayCommonDegradeItem m_degradeItem;

	public LruGameObjectPool<EEPBehavior> BehaviorPool => m_BehaviorPool;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		AddListener();
		AddTimer();
		if (!m_EEPPrefab)
		{
			m_EEPPrefab = new GameObject("EEPTemplate");
			AzurWorld.Instance.SetGameObjectAttachToNode(m_EEPPrefab, "[Node-EEPNode]");
		}
		m_BehaviorPool.Init(m_EEPPrefab, AzurWorld.Instance.GetWorldNode("[Node-Preparing]"), PoolConst.LruStrategy.SlowReact);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		RemoveTimer();
		RemoveListener();
		foreach (EEPUnit value in m_ID2UnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_ID2UnitDict.Clear();
		foreach (EEPUnit value2 in m_DynamicID2UnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value2);
		}
		m_DynamicID2UnitDict.Clear();
		ClearAllEEPProgress();
		m_BehaviorPool.Dispose();
		UnityEngine.Object.Destroy(m_EEPPrefab);
		m_EEPPrefab = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		base.OnUpdate(deltaTime);
		foreach (EEPUnit value in m_ID2UnitDict.Values)
		{
			value.Update(deltaTime);
		}
		foreach (EEPUnit value2 in m_DynamicID2UnitDict.Values)
		{
			value2.Update(deltaTime);
		}
	}

	public void LoadSceneEEP(int sceneID)
	{
		UnloadAllEEP();
		ResetIdRule();
		EEPStore store = StoreManager.GetStore<EEPStore>();
		foreach (KeyValuePair<int, TDWorldEep> item in TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance())
		{
			if (item.Value.worldMapID == sceneID)
			{
				EEPData eventData = store.GetEventData(item.Key);
				if (eventData != null && eventData.status == 0)
				{
					CreateEEP(item.Key, eventData.templateId);
				}
			}
		}
	}

	public void UnloadAllEEP()
	{
		foreach (EEPUnit value in m_ID2UnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_ID2UnitDict.Clear();
		foreach (EEPUnit value2 in m_DynamicID2UnitDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value2);
		}
		m_DynamicID2UnitDict.Clear();
		ClearAllEEPProgress();
	}

	public EEPUnit CreateEEP(int eepID, int eepTemplateID)
	{
		if (!m_ID2UnitDict.TryGetValue(eepID, out var value))
		{
			ClearEEPProgress((uint)eepID);
			value = AzurWorld.unitMatrix.ProduceAzurUnit<EEPUnit>();
			value.Create(VarList.Get() < eepID < eepTemplateID);
			m_ID2UnitDict.Add(eepID, value);
		}
		return value;
	}

	public EEPUnit CreateDynamicEEP(int eepTemplateID, Vector3 position, Quaternion rotation)
	{
		uint num = FetchId();
		ClearEEPProgress(num);
		EEPUnit eEPUnit = AzurWorld.unitMatrix.ProduceAzurUnit<EEPUnit>();
		eEPUnit.Create(VarList.Get() < 0 < eepTemplateID < num < position < rotation);
		m_DynamicID2UnitDict.Add(num, eEPUnit);
		return eEPUnit;
	}

	public void RemoveEEP(int eepID)
	{
		if (m_ID2UnitDict.TryGetValue(eepID, out var value))
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
			m_ID2UnitDict.Remove(eepID);
			ClearEEPProgress((uint)eepID);
		}
	}

	public void RemoveDynamicEEP(uint dynamicID)
	{
		if (m_DynamicID2UnitDict.TryGetValue(dynamicID, out var value))
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
			m_DynamicID2UnitDict.Remove(dynamicID);
			ClearEEPProgress(dynamicID);
		}
	}

	public List<EEPUnit> GetRunningEEPUnits()
	{
		List<EEPUnit> list = new List<EEPUnit>();
		foreach (EEPUnit value in m_ID2UnitDict.Values)
		{
			if (value != null && value.process != null)
			{
				EEPProcess.EProcessStatus status = value.process.GetStatus();
				if (status == EEPProcess.EProcessStatus.Filter || status == EEPProcess.EProcessStatus.Running)
				{
					list.Add(value);
				}
			}
		}
		foreach (EEPUnit value2 in m_DynamicID2UnitDict.Values)
		{
			if (value2 != null && value2.process != null)
			{
				EEPProcess.EProcessStatus status2 = value2.process.GetStatus();
				if (status2 == EEPProcess.EProcessStatus.Filter || status2 == EEPProcess.EProcessStatus.Running)
				{
					list.Add(value2);
				}
			}
		}
		return list;
	}

	public bool CheckEntityAndNotify(int entityId)
	{
		List<EEPUnit> runningEEPUnits = GetRunningEEPUnits();
		if (runningEEPUnits == null || runningEEPUnits.Count == 0)
		{
			return false;
		}
		foreach (EEPUnit item in runningEEPUnits)
		{
			if (item != null && item.process != null && item.process.IsEntityCreatedByAction(entityId))
			{
				NotifyEEPProgress(item.GetEEPUniqueID());
				return true;
			}
		}
		return false;
	}

	public int RegisterEEPProgressCallback(uint uniqueId, Action<uint> callback)
	{
		if (callback == null)
		{
			return -1;
		}
		int num = m_ProgressCallbackIdCounter++;
		EEPProgressCallbackData item = new EEPProgressCallbackData
		{
			callbackId = num,
			uniqueId = uniqueId,
			callback = callback
		};
		m_ProgressCallbacks.Add(item);
		return num;
	}

	public void UnregisterEEPProgressCallback(int callbackId)
	{
		for (int num = m_ProgressCallbacks.Count - 1; num >= 0; num--)
		{
			if (m_ProgressCallbacks.get_Item(num).callbackId == callbackId)
			{
				m_ProgressCallbacks.RemoveAt(num);
				break;
			}
		}
	}

	public bool TryConsumeEEPProgress(uint uniqueId)
	{
		if (!m_PendingEEPProgressDict.TryGetValue(uniqueId, out var value) || value <= 0)
		{
			return false;
		}
		if (value == 1)
		{
			m_PendingEEPProgressDict.Remove(uniqueId);
		}
		else
		{
			m_PendingEEPProgressDict.set_Item(uniqueId, value - 1);
		}
		return true;
	}

	private void ClearEEPProgress(uint uniqueId)
	{
		m_PendingEEPProgressDict.Remove(uniqueId);
		for (int num = m_ProgressCallbacks.Count - 1; num >= 0; num--)
		{
			if (m_ProgressCallbacks.get_Item(num).uniqueId == uniqueId)
			{
				m_ProgressCallbacks.RemoveAt(num);
			}
		}
	}

	private void ClearAllEEPProgress()
	{
		m_PendingEEPProgressDict.Clear();
		m_ProgressCallbacks.Clear();
	}

	internal void NotifyEEPProgress(uint uniqueId)
	{
		for (int i = 0; i < m_ProgressCallbacks.Count; i++)
		{
			EEPProgressCallbackData eEPProgressCallbackData = m_ProgressCallbacks.get_Item(i);
			if (eEPProgressCallbackData.uniqueId == uniqueId && eEPProgressCallbackData.callback != null)
			{
				m_ProgressCallbacks.RemoveAt(i);
				eEPProgressCallbackData.callback(uniqueId);
				return;
			}
		}
		m_PendingEEPProgressDict.set_Item(uniqueId, m_PendingEEPProgressDict.GetValueOrDefault(uniqueId) + 1);
	}

	private void AddListener()
	{
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoWorldEcologySync, OnWorldEcologySync);
	}

	private void RemoveListener()
	{
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoWorldEcologySync, OnWorldEcologySync);
	}

	private void AddTimer()
	{
		m_TimerId = TimerMgr.instance.Repeat(Refresh, 10f);
	}

	private void RemoveTimer()
	{
		if (m_TimerId > 0)
		{
			TimerMgr.instance.Stop(m_TimerId);
		}
	}

	private void Refresh(float deltaTime)
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter != null && proxyCenter.curWorldType == EWorldType.World)
		{
			EEPStore store = StoreManager.GetStore<EEPStore>();
			store.ClearExpiredRewardConfirmations();
			RefreshAllEEP();
			store.SendReqRefresh();
		}
	}

	private void RefreshAllEEP()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, EEPUnit> item in m_ID2UnitDict)
		{
			int key = item.Key;
			if (item.Value.isEnded)
			{
				list.Add(key);
			}
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		EEPStore store = StoreManager.GetStore<EEPStore>();
		foreach (int item2 in list)
		{
			RemoveEEP(item2);
			EEPData eventData = store.GetEventData(item2);
			if (eventData != null)
			{
				TDWorldEep data = TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetData(eventData.id);
				if (data != null && data.worldMapID == curWorldId && eventData.status == 0 && !store.IsRewardConfirming((uint)eventData.id))
				{
					CreateEEP(eventData.id, eventData.templateId);
				}
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void OnWorldEcologySync(int protoId, object netInfo)
	{
		if (!(netInfo is SCWorldEcologySync sCWorldEcologySync))
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		EEPStore store = StoreManager.GetStore<EEPStore>();
		foreach (EcologyEvent eventData2 in sCWorldEcologySync.eventDatas)
		{
			store.SyncEventData(eventData2);
			EEPData eventData = store.GetEventData((int)eventData2.id);
			if (eventData != null)
			{
				TDWorldEep data = TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetData(eventData.id);
				if (data != null && data.worldMapID == curWorldId && eventData.status == 0 && !store.IsRewardConfirming((uint)eventData.id))
				{
					CreateEEP(eventData.id, eventData.templateId);
				}
			}
		}
		if (sCWorldEcologySync.delEvents != null)
		{
			uint[] delEvents = sCWorldEcologySync.delEvents;
			foreach (uint num in delEvents)
			{
				store.SyncDelEvent(num);
				RemoveEEP((int)num);
			}
		}
	}

	public void ResetIdRule()
	{
		m_IdRecord = (uint)(AzurWorld.Instance.CurWorldId * 1000000);
	}

	private uint FetchId()
	{
		m_IdRecord++;
		return m_IdRecord;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("EEPManager.OnUpdate", Macro.EWorldDegradeSlot.EEPManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
