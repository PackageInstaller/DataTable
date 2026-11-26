using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RandomEventManager : BasePlay
{
	public struct FilterEntities
	{
		public Vector3 center;

		public float radius;

		public List<int> worldMapIds;

		public Dictionary<int, List<int>> groupIndex;

		public Dictionary<int, List<int>> groupWorldMapId;
	}

	private Dictionary<int, WorldRandomEvtInst> m_evtHandleDict = new Dictionary<int, WorldRandomEvtInst>();

	private Dictionary<int, EntityHandle> m_detachedEntityDict = new Dictionary<int, EntityHandle>();

	private HashSet<int> m_detachedCompletePendingEvtIds = new HashSet<int>();

	private List<int> m_tempList = new List<int>();

	private List<WorldRewardData> m_rewardList = new List<WorldRewardData>();

	private bool m_isInBattle;

	private string m_curSceneName;

	private bool m_hasInited;

	private List<int> m_ReportEvtIdList = new List<int>();

	private Action<ERandomEvtEntityEvtType, VarList> m_EvtCb;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private const float ForceClearExtraRange = 100f;

	private float m_curTime;

	private float m_interval = 1f;

	private Dictionary<int, RandomEvtLocalData> m_localDataDict = new Dictionary<int, RandomEvtLocalData>();

	private int m_UpdateTriggerTimerId;

	private int m_AssetLoadedCount;

	private int m_TotalAssetToLoadCount;

	public Dictionary<int, WorldRandomEvtInst> EventHandleDict => m_evtHandleDict;

	public int ShouldReport(int evtId)
	{
		if (!m_ReportEvtIdList.Contains(evtId))
		{
			return 0;
		}
		return 1;
	}

	public bool TryGetReward(Entity entity)
	{
		foreach (KeyValuePair<int, WorldRandomEvtInst> item in m_evtHandleDict)
		{
			EntityHandle entity2 = item.Value.GetEntity();
			if (entity2 != null && entity2.IsValid() && entity2.entity == entity)
			{
				item.Value.StepEnd();
				return true;
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, EntityHandle> item2 in m_detachedEntityDict)
		{
			EntityHandle value = item2.Value;
			if (value != null && value.IsValid() && value.entity == entity)
			{
				num = item2.Key;
				break;
			}
		}
		if (num <= 0 || !m_localDataDict.TryGetValue(num, out var value2))
		{
			return false;
		}
		int step = value2.curStep + 1;
		CSWorldEventStep cSWorldEventStep = ProtoFactory.Get<CSWorldEventStep>();
		cSWorldEventStep.cfgId = (uint)num;
		cSWorldEventStep.step = (uint)step;
		cSWorldEventStep.eventType = (uint)ShouldReport(num);
		Vector3 position = entity.transform.position;
		cSWorldEventStep.pos = ProtoFactory.Get<Position3f>();
		cSWorldEventStep.pos.x = position.x;
		cSWorldEventStep.pos.y = position.y;
		cSWorldEventStep.pos.z = position.z;
		RandomEventLog.Print($"KEYP:Detached evtId [{num}] step [{value2.curStep}] [{cSWorldEventStep.eventType}] [{position.x}] [{position.y}] [{position.z}] try to complete!");
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldEventStep, cSWorldEventStep, null, isMask: false);
		m_detachedEntityDict.Remove(num);
		m_detachedCompletePendingEvtIds.Add(num);
		return true;
	}

	public void RegEntityEvt(Action<ERandomEvtEntityEvtType, VarList> cb)
	{
		m_EvtCb = (Action<ERandomEvtEntityEvtType, VarList>)Delegate.Combine(m_EvtCb, cb);
	}

	public void UnRegEntityEvt(Action<ERandomEvtEntityEvtType, VarList> cb)
	{
		m_EvtCb = (Action<ERandomEvtEntityEvtType, VarList>)Delegate.Remove(m_EvtCb, cb);
	}

	public void OnTriggerEntityEvt(ERandomEvtEntityEvtType evtType, VarList varList)
	{
		m_EvtCb?.Invoke(evtType, varList);
	}

	public void ClientCreateEvt(int evtId, int step = 1)
	{
		RefreshLocalData(evtId, step, (int)TimeUtility.NowServer, isAllSync: false);
	}

	public void DestoryEvt(int evtId)
	{
		if (m_evtHandleDict.TryGetValue(evtId, out var value))
		{
			value.RaiseOvertimeMsg();
			value.Destroy();
			ClassManager.Free(value);
			m_evtHandleDict.Remove(evtId);
		}
		if (m_localDataDict.TryGetValue(evtId, out var value2))
		{
			value2.ResetEvtState();
		}
	}

	public void DestoryEvtPreserveEntity(int evtId)
	{
		if (m_evtHandleDict.TryGetValue(evtId, out var value))
		{
			EntityHandle entityHandle = value.DetachEntity();
			if (entityHandle == null || !entityHandle.IsValid())
			{
				DestoryEvt(evtId);
				return;
			}
			m_detachedEntityDict.set_Item(evtId, entityHandle);
			value.RaiseOvertimeMsg();
			value.Destroy();
			ClassManager.Free(value);
			m_evtHandleDict.Remove(evtId);
		}
	}

	public int TryGetEvtStep(int evtID)
	{
		if (m_evtHandleDict.TryGetValue(evtID, out var value))
		{
			return value.GetStep();
		}
		return -1;
	}

	public int TryGetEvtGroupStep(int evtGroup)
	{
		foreach (KeyValuePair<int, WorldRandomEvtInst> item in m_evtHandleDict)
		{
			WorldRandomEvtInst value = item.Value;
			if (value.GetEvtGroup() == evtGroup)
			{
				return value.GetStep();
			}
		}
		return -1;
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		if (!m_hasInited)
		{
			m_hasInited = true;
			OnSelfInit();
		}
	}

	private void OnSelfInit()
	{
		NetManager.AddListener(CSProtoIDType.CSProtoWorldAllEventInfo, OnSyncAllEventInfo);
		NetManager.AddListener(CSProtoIDType.CSProtoWorldEventInfo, OnSyncSingleEventInfo);
		NetManager.AddListener(CSProtoIDType.CSProtoWorldEventTrigger, OnSyncTriggerEvtRsp);
		NetManager.AddListener(CSProtoIDType.CSProtoWorldEventStep, OnRecvRewards);
		EventAdapter<EGraphEvent>.instance.Listen(EGraphEvent.OnRandomEvtSendToBevTreeEvt, OnRecvBevTreeEvt);
		EventAdapter<EGraphEvent>.instance.Listen(EGraphEvent.OnRandomEvtSendToBlueprintEvt, OnRecvBlueprintEvt);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTableReady, OnTableReady);
		if (TableMgr.TableLoadReady())
		{
			OnTableReady();
		}
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		InitAllEvtTrigger(AzurWorld.Instance.CurWorldId);
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		ClearAllRunningData(forceAll: true);
		ClearDetachedEntities();
		TimerMgr.instance.Stop(m_UpdateTriggerTimerId);
		m_UpdateTriggerTimerId = 0;
	}

	private void OnSelfDestroy()
	{
		foreach (KeyValuePair<int, RandomEvtLocalData> item in m_localDataDict)
		{
			ClassManager.Free(item.Value);
		}
		m_localDataDict.Clear();
		UnregistEvt();
	}

	private void OnTableReady()
	{
		InitReportEvtIdList();
	}

	private void OnTableReady(EWorldEvent id, VarList args)
	{
		OnTableReady();
	}

	private void InitReportEvtIdList()
	{
		TDGameTable.QueryString(ConstType.RANDOM_EVT_REPORT_ID).ToListInt(m_ReportEvtIdList);
	}

	private void OnExitBattle(EWorldEvent id, VarList args)
	{
		if (m_isInBattle)
		{
			m_isInBattle = false;
			UpdateAllEvtData(force: true);
		}
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		m_isInBattle = true;
		ClearInvolvingData();
	}

	private void OnRecvRewards(int arg1, object arg2)
	{
		if (arg2 is Rewards rewards)
		{
			WorldHelper.GetRewardData(rewards, m_rewardList);
			if (m_rewardList.Count != 0)
			{
				WorldAdapter.ShowCommonRewards(m_rewardList, (int)rewards.src);
			}
		}
	}

	public void ClearAllRunningData(bool forceAll = false)
	{
		m_tempList.Clear();
		foreach (KeyValuePair<int, WorldRandomEvtInst> item in m_evtHandleDict)
		{
			int key = item.Key;
			WorldRandomEvtInst value = item.Value;
			RandomEvtLocalData.StepState stepState = RandomEvtLocalData.StepState.None;
			if (m_localDataDict.TryGetValue(key, out var value2))
			{
				stepState = value2.GetStepState();
			}
			if (forceAll || (value.HasStart() && stepState == RandomEvtLocalData.StepState.InMiddleStep))
			{
				m_tempList.Add(key);
			}
		}
		for (int i = 0; i < m_tempList.Count; i++)
		{
			int key2 = m_tempList.get_Item(i);
			if (m_evtHandleDict.TryGetValue(key2, out var value3))
			{
				value3.Destroy();
				ClassManager.Free(value3);
				m_evtHandleDict.Remove(key2);
			}
			if (m_localDataDict.TryGetValue(key2, out var value4))
			{
				value4.ResetEvtState();
			}
		}
	}

	private void ClearInvolvingData(bool force = false)
	{
		m_tempList.Clear();
		foreach (KeyValuePair<int, WorldRandomEvtInst> item in m_evtHandleDict)
		{
			int key = item.Key;
			WorldRandomEvtInst value = item.Value;
			RandomEvtLocalData.StepState stepState = RandomEvtLocalData.StepState.None;
			if (m_localDataDict.TryGetValue(key, out var value2))
			{
				stepState = value2.GetStepState();
			}
			if (force || (value.HasStart() && stepState != RandomEvtLocalData.StepState.None && CheckEvtInvolving(value)))
			{
				m_tempList.Add(key);
			}
		}
		for (int i = 0; i < m_tempList.Count; i++)
		{
			int num = m_tempList.get_Item(i);
			if (!FilterNoInterruptEvent(num))
			{
				if (m_evtHandleDict.TryGetValue(num, out var value3))
				{
					value3.Destroy();
					ClassManager.Free(value3);
					m_evtHandleDict.Remove(num);
				}
				if (m_localDataDict.TryGetValue(num, out var value4))
				{
					value4.ResetEvtState();
				}
			}
		}
	}

	private bool FilterNoInterruptEvent(int evtId)
	{
		TDWorldEvent data = TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetData(evtId);
		if (data == null)
		{
			return false;
		}
		TDWorldBlueprint data2 = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(data.blueprintID);
		if (data2 == null)
		{
			return false;
		}
		string[] path = data2.path;
		if (path.Length < 1)
		{
			return false;
		}
		if (path[0].Contains("worldEvent_egg"))
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRandomEvtInvolvingBattle, VarList.Get() < evtId);
			return true;
		}
		return false;
	}

	private bool CheckEvtInvolving(WorldRandomEvtInst handler)
	{
		foreach (int entityId in handler.EntityIdList)
		{
			if (EntityManager.GetEntity(entityId)?.entity is MonsterEntity monsterEntity)
			{
				EWorldEnemyState currentEnemyState = monsterEntity.data.BelongGroup.CurrentEnemyState;
				if (currentEnemyState == EWorldEnemyState.Battle || currentEnemyState == EWorldEnemyState.EnteringBattle)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		TimerMgr.instance.Stop(m_UpdateTriggerTimerId);
		m_UpdateTriggerTimerId = 0;
		m_hasInited = false;
		OnSelfDestroy();
		m_EvtCb = null;
		foreach (KeyValuePair<int, WorldRandomEvtInst> item in m_evtHandleDict)
		{
			item.Value.Destroy();
			ClassManager.Free(item.Value);
		}
		m_evtHandleDict.Clear();
		ClearDetachedEntities();
		m_isInBattle = false;
		m_curSceneName = string.Empty;
		m_rewardList.Clear();
	}

	private bool HasDetachedEntity(int evtId)
	{
		if (!m_detachedEntityDict.TryGetValue(evtId, out var value))
		{
			return false;
		}
		if (value == null || !value.IsValid())
		{
			m_detachedEntityDict.Remove(evtId);
			return false;
		}
		return true;
	}

	private void ClearDetachedEntities()
	{
		m_tempList.Clear();
		foreach (KeyValuePair<int, EntityHandle> item in m_detachedEntityDict)
		{
			EntityHandle value = item.Value;
			if (value != null && value.IsValid())
			{
				AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(value);
				m_tempList.Add(value.entity.data.entityId);
			}
		}
		m_detachedEntityDict.Clear();
		m_detachedCompletePendingEvtIds.Clear();
		for (int i = 0; i < m_tempList.Count; i++)
		{
			EntityManager.RemoveEntityWithEntityId(m_tempList.get_Item(i));
		}
		m_tempList.Clear();
	}

	private void UnregistEvt()
	{
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldAllEventInfo, OnSyncAllEventInfo);
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldEventInfo, OnSyncSingleEventInfo);
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldEventTrigger, OnSyncTriggerEvtRsp);
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldEventStep, OnRecvRewards);
		EventAdapter<EGraphEvent>.instance.Cancel(EGraphEvent.OnRandomEvtSendToBevTreeEvt, OnRecvBevTreeEvt);
		EventAdapter<EGraphEvent>.instance.Cancel(EGraphEvent.OnRandomEvtSendToBlueprintEvt, OnRecvBlueprintEvt);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTableReady, OnTableReady);
	}

	private void OnRecvBevTreeEvt(EGraphEvent id, VarList args)
	{
		WorldRandomEvtInst value;
		if (args == null)
		{
			MJLog.LogError("发送给行为树没有参数", ELogModule.RandomEvent);
		}
		else if (!(args.GetObject(2) as IGraphEvtArgs is RandomEvtGraphArgs randomEvtGraphArgs))
		{
			MJLog.LogError("发送给行为树参数错误参数", ELogModule.RandomEvent);
		}
		else if (!m_evtHandleDict.TryGetValue(randomEvtGraphArgs.evtId, out value) || value == null)
		{
			MJLog.LogError("发送给行为树参数错误参数随机事件id：{0} 没有找到实例", randomEvtGraphArgs.evtId, ELogModule.RandomEvent);
		}
		else
		{
			value.OnHandleBevTreeEvt(args, randomEvtGraphArgs);
		}
	}

	private void OnRecvBlueprintEvt(EGraphEvent id, VarList args)
	{
		if (args != null && args.GetObject(2) as IGraphEvtArgs is RandomEvtGraphArgs randomEvtGraphArgs && m_evtHandleDict.TryGetValue(randomEvtGraphArgs.evtId, out var value))
		{
			value?.OverrideBlueprintParams(args);
		}
	}

	private void OnSyncTriggerEvtRsp(int arg1, object arg2)
	{
		SCWorldEventInfo info = arg2 as SCWorldEventInfo;
		RefreshSingle(info);
	}

	private void OnSyncAllEventInfo(int arg1, object arg2)
	{
		if (!(arg2 is SCWorldAllEventInfoNtf sCWorldAllEventInfoNtf))
		{
			return;
		}
		for (int i = 0; i < sCWorldAllEventInfoNtf.allEventInfoes.Count; i++)
		{
			WorldEventStepInfo worldEventStepInfo = sCWorldAllEventInfoNtf.allEventInfoes.get_Item(i);
			int cfgId = (int)worldEventStepInfo.cfgId;
			TDWorldEvent data = TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetData(cfgId);
			if (!(null == data) && data.worldMapID == AzurWorld.Instance.CurWorldId)
			{
				int step = (int)worldEventStepInfo.step;
				int beginTime = (int)worldEventStepInfo.beginTime;
				RefreshLocalData(cfgId, step, beginTime, isAllSync: true);
			}
		}
	}

	private void OnSyncSingleEventInfo(int arg1, object arg2)
	{
		SCWorldEventInfo info = arg2 as SCWorldEventInfo;
		RefreshSingle(info);
	}

	private void RefreshSingle(SCWorldEventInfo info)
	{
		if (info == null || info.infos == null)
		{
			return;
		}
		for (int i = 0; i < info.infos.Count; i++)
		{
			WorldEventStepInfo worldEventStepInfo = info.infos.get_Item(i);
			int cfgId = (int)worldEventStepInfo.cfgId;
			TDWorldEvent data = TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetData(cfgId);
			if (!(null == data) && data.worldMapID == AzurWorld.Instance.CurWorldId)
			{
				int step = (int)worldEventStepInfo.step;
				int beginTime = (int)worldEventStepInfo.beginTime;
				RefreshLocalData(cfgId, step, beginTime, isAllSync: false);
			}
		}
	}

	private void RefreshLocalData(int evtId, int step, int beginTime, bool isAllSync)
	{
		bool flag = m_evtHandleDict.TryGetValue(evtId, out var value);
		if (m_localDataDict.TryGetValue(evtId, out var value2))
		{
			if (!flag || (value2.curStep == value2.overTimeStep && step == 1) || (value2.curStep == value2.stepCount - 1 && step == 1))
			{
				value2.beginTime = beginTime;
			}
			value2.curStep = step;
		}
		if (value2 != null)
		{
			if (m_detachedCompletePendingEvtIds.Contains(evtId) && (step == 1 || step >= value2.stepCount))
			{
				m_detachedCompletePendingEvtIds.Remove(evtId);
			}
			bool flag2 = HasDetachedEntity(evtId) || m_detachedCompletePendingEvtIds.Contains(evtId);
			if (!flag && !flag2 && value2.GetStepState() != RandomEvtLocalData.StepState.Last && value2.GetStepState() != RandomEvtLocalData.StepState.Zero)
			{
				value = ClassManager.Get<WorldRandomEvtInst>();
				m_evtHandleDict.set_Item(evtId, value);
				value.Init(evtId);
			}
			value?.InitStep(step);
			UpdateEvtData(value2, needReq: false);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		foreach (KeyValuePair<int, WorldRandomEvtInst> item in m_evtHandleDict)
		{
			item.Value?.Update(Time.deltaTime);
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("RandomEventManager.OnUpdate", Macro.EWorldDegradeSlot.RandomEventManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public IReadOnlyList<Vector3> GetPosList(int evtId)
	{
		if (!m_evtHandleDict.TryGetValue(evtId, out var value) || value == null)
		{
			return null;
		}
		return value.GetPosList();
	}

	public Vector3 GetEvtPos(int evtId)
	{
		if (!m_evtHandleDict.TryGetValue(evtId, out var value) || value == null)
		{
			return Vector3.zero;
		}
		return value.GetEvtPos();
	}

	public bool TryRefreshEntities(int evtId, int needCount)
	{
		if (!m_evtHandleDict.TryGetValue(evtId, out var value) || value == null)
		{
			return false;
		}
		return value.RefreshEntities(needCount);
	}

	public void AddEvtBlueprintHandle(int evtId, IWorldRandomEvtBlueprintHandle blueprintHandle)
	{
		if (blueprintHandle != null && evtId != 0 && m_evtHandleDict.TryGetValue(evtId, out var value))
		{
			value.SetBlueprintHandle(blueprintHandle);
		}
	}

	public bool IsEntityBelong(int evtId, int entityId)
	{
		if (!m_evtHandleDict.TryGetValue(evtId, out var value) || value == null)
		{
			return false;
		}
		return value.IsEntityBelong(entityId);
	}

	public void ResetRandomEventEntitySelect(int evtId)
	{
		if (!m_evtHandleDict.TryGetValue(evtId, out var value) || value == null)
		{
			return;
		}
		double nowServer = TimeUtility.NowServer;
		foreach (KeyValuePair<int, RandomEvtLocalData> item in m_localDataDict)
		{
			item.Value.lastCheckTime = (int)nowServer;
		}
		RandomEventLog.Print($"KEYP:evtId [{evtId}] ResetRandomEventEntitySelect!");
		value.ClearEntityList();
	}

	public WorldRandomEvtInst GetRandomEventHandle(int evtId)
	{
		return m_evtHandleDict.GetValueOrDefault(evtId);
	}

	public void RegisterEventEntityIDs(int evtId, List<int> entityIDList)
	{
		GetRandomEventHandle(evtId)?.RegisterEntityIDList(entityIDList);
	}

	public void UnregisterEventEntityIDs(int evtId, List<int> entityIDList)
	{
		GetRandomEventHandle(evtId)?.UnregisterEntityIDList(entityIDList);
	}

	private void InitAllEvtTrigger(int cityId)
	{
		TimerMgr.instance.Stop(m_UpdateTriggerTimerId);
		foreach (KeyValuePair<int, RandomEvtLocalData> item in m_localDataDict)
		{
			ClassManager.Free(item.Value);
		}
		m_localDataDict.Clear();
		m_AssetLoadedCount = 0;
		m_TotalAssetToLoadCount = 0;
		foreach (KeyValuePair<int, TDWorldEvent> item2 in TDBaseTable<TDWorldEventTable, TDWorldEvent, int>.GetInstance())
		{
			TDWorldEvent evt = item2.Value;
			if (evt.worldMapID != cityId)
			{
				continue;
			}
			RandomEvtLocalData data = ClassManager.Get<RandomEvtLocalData>();
			data.cfgId = evt.id;
			data.checkCD = evt.checkCD;
			data.stepCount = evt.stepCount;
			data.reward = evt.dropID;
			data.overTimeInterval = evt.overtime;
			data.overTimeStep = evt.overtimeResult;
			WorldHelper.DeepCopy(evt.GetCondList(), ref data.checkCond);
			m_localDataDict.set_Item(evt.id, data);
			if (!string.IsNullOrEmpty(evt.assetName))
			{
				m_TotalAssetToLoadCount++;
				string address = StringTool.Format("Config/World/RandomEvt/{0}.asset", evt.assetName);
				AssetManager.Instance.LoadAssetAsync<RandomEvtConfig>(address, EAssetOperationModule.World, (AssetOperation op) =>
				{
					OnRandomEvtConfigLoaded(op, evt, data);
				}, AssetLoadPriority.GetPriority("World_RandomEvt"));
			}
		}
	}

	private void OnRandomEvtConfigLoaded(AssetOperation op, TDWorldEvent worldEvent, RandomEvtLocalData localData)
	{
		RandomEvtConfig asset = op.GetAsset<RandomEvtConfig>();
		if (null != asset && asset.posList.Count > 0)
		{
			List<CheckPosData> checkPosList = worldEvent.GetCheckPosList(asset.posList.get_Item(0).pos);
			for (int i = 0; i < checkPosList.Count; i++)
			{
				localData.checkPosDataList.Add(checkPosList.get_Item(i));
			}
		}
		op.Dispose();
		m_AssetLoadedCount++;
		CheckLoaded();
	}

	private void CheckLoaded()
	{
		if (m_AssetLoadedCount == m_TotalAssetToLoadCount && m_localDataDict.Count > 0)
		{
			m_UpdateTriggerTimerId = TimerMgr.instance.Repeat(UpdateAllTrigger, 1f);
		}
	}

	private void UpdateAllTrigger(float d)
	{
		if (!m_isInBattle)
		{
			UpdateAllEvtData(force: false);
		}
	}

	private void UpdateAllEvtData(bool force)
	{
		double nowServer = TimeUtility.NowServer;
		foreach (KeyValuePair<int, RandomEvtLocalData> item in m_localDataDict)
		{
			RandomEvtLocalData value = item.Value;
			if (force || !(nowServer - (double)value.lastCheckTime < (double)value.checkCD))
			{
				UpdateEvtData(value, needReq: true);
			}
		}
	}

	private void UpdateEvtData(RandomEvtLocalData data, bool needReq)
	{
		Vector3 mainPlayerPos = GetMainPlayerPos();
		bool flag = true;
		for (int i = 0; i < data.checkPosDataList.Count; i++)
		{
			CheckPosData checkPosData = data.checkPosDataList.get_Item(i);
			bool flag2 = false;
			if (flag)
			{
				flag2 = !WorldHelper.IsInRange(mainPlayerPos, checkPosData.pos, checkPosData.range + 100f);
				if (!flag2)
				{
					flag = false;
				}
			}
			if (!flag2 && WorldHelper.IsInRange(mainPlayerPos, checkPosData.pos, checkPosData.range))
			{
				UpdateInRangeEvtData(data, needReq);
				return;
			}
		}
		if (flag && m_evtHandleDict.TryGetValue(data.cfgId, out var value) && value != null)
		{
			data.ResetEvtState();
			value.Destroy();
			ClassManager.Free(value);
			m_evtHandleDict.Remove(data.cfgId);
		}
	}

	private void UpdateInRangeEvtData(RandomEvtLocalData data, bool needReq)
	{
		if (!AzurWorld.ConditionMgr.CheckCond(data.checkCond))
		{
			return;
		}
		data.lastCheckTime = (int)TimeUtility.NowServer;
		m_evtHandleDict.TryGetValue(data.cfgId, out var value);
		RandomEvtLocalData.StepState stepState = data.GetStepState();
		if (data.IsOvertime() && data.curStep > 0)
		{
			bool flag = ((data.reward != null && data.reward.Count != 0) ? (data.curStep < data.stepCount - 1) : (data.curStep < data.stepCount));
			if ((value != null) & flag)
			{
				value.RaiseOvertimeMsg();
				value.ForceReqSetStep(data.overTimeStep);
				return;
			}
		}
		switch (stepState)
		{
		case RandomEvtLocalData.StepState.FirstOrLastTwo:
			value?.StartStep();
			break;
		case RandomEvtLocalData.StepState.Zero:
			if (needReq)
			{
				CSWorldEventTrigger cSWorldEventTrigger2 = new CSWorldEventTrigger();
				cSWorldEventTrigger2.cfgId = (uint)data.cfgId;
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldEventTrigger, cSWorldEventTrigger2, null, isMask: false);
			}
			break;
		case RandomEvtLocalData.StepState.Last:
			value?.StartStep();
			if (needReq)
			{
				CSWorldEventTrigger cSWorldEventTrigger = new CSWorldEventTrigger();
				cSWorldEventTrigger.cfgId = (uint)data.cfgId;
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldEventTrigger, cSWorldEventTrigger, null, isMask: false);
			}
			break;
		case RandomEvtLocalData.StepState.InMiddleStep:
			if (value != null)
			{
				if (value.HasStart())
				{
					value.StartStep();
				}
				else
				{
					value.ForceReqSetStep(1);
				}
			}
			break;
		}
	}

	private Vector3 GetMainPlayerPos()
	{
		if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity.transform == null)
		{
			return Vector3.zero;
		}
		return EntityManager.ControllingEntity.entity.transform.position;
	}
}
