using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OpEventWorldBossModule : Singleton<OpEventWorldBossModule>, IOperationsEventSub, CNetOpEventWorldBoss, INetClientModule, IResidentActivitySource
{
	private Dictionary<int, TrialResidentActivityData> _activityMap = new Dictionary<int, TrialResidentActivityData>();

	private HashSet<int> _previousActiveIds = new HashSet<int>();

	private int _settlementEventCfgId;

	private bool _worldBossRequestInFlight;

	private bool _hasPendingSettlementReturn;

	private bool _worldBossInputLockHeld;

	public OperateEventsType type => OperateEventsType.WorldBossEvent;

	public static CNetOpEventWorldBoss NetCore => Singleton<OpEventWorldBossModule>.Instance;

	public event Action<TrialResidentActivityData> OnActivityAdded;

	public event Action<int> OnActivityRemoved;

	private OpEventWorldBossModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		Singleton<TrialResidentActivityModule>.Instance.RegisterSource(this);
		AddEventListener();
	}

	private void AddEventListener()
	{
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnWorldBossBattleViewStart);
	}

	private void RemoveEventListener()
	{
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnWorldBossBattleViewStart);
	}

	private void CheckFuncOpen(int functionId)
	{
		if (functionId == 10035)
		{
			RefreshTrialResidentActivity();
		}
	}

	public List<TrialResidentActivityData> FetchCurrentActivities()
	{
		_activityMap.Clear();
		List<int> list = ListPool<int>.Get();
		Singleton<OperationsEventModule>.Instance.GetAllOpenOperationsInfos(list, OperateEventsFunctionEntry.UITrial);
		foreach (int item in list)
		{
			TryAddActivity(item);
		}
		_previousActiveIds = new HashSet<int>(list);
		ListPool<int>.Put(list);
		return new List<TrialResidentActivityData>(_activityMap.Values);
	}

	public void NotifyAllEventStatus()
	{
		RefreshTrialResidentActivity();
	}

	private void RefreshTrialResidentActivity()
	{
		List<int> list = ListPool<int>.Get();
		Singleton<OperationsEventModule>.Instance.GetAllOpenOperationsInfos(list, OperateEventsFunctionEntry.UITrial);
		foreach (int item in list)
		{
			if (!_previousActiveIds.Contains(item))
			{
				TryAddActivity(item);
			}
		}
		foreach (int previousActiveId in _previousActiveIds)
		{
			if (!list.Contains(previousActiveId))
			{
				TryRemoveActivity(previousActiveId);
			}
		}
		_previousActiveIds = new HashSet<int>(list);
		ListPool<int>.Put(list);
	}

	private void TryAddActivity(int eventCfgId)
	{
		if (!_activityMap.ContainsKey(eventCfgId) && Singleton<OperationsEventModule>.Instance.TryGetOperationEventInfo(eventCfgId, out var opInfo) && opInfo.cfgInfo.Type == 201 && opInfo.centralWorldBossData != null)
		{
			TrialResidentActivityData trialResidentActivityData = ClassPool<TrialResidentActivityData>.Get();
			CfgWorldBossEvent cfgWorldBossEvent = TableCenter.worldBossEvent.Get(opInfo.centralWorldBossData.bossCid);
			CfgMonster cfgMonster = TableCenter.monster.Get(cfgWorldBossEvent.Monster);
			trialResidentActivityData.Sync(opInfo.eventCfgId, opInfo.cfgInfo.Name, APIUIWorldBossMain.WorldBossResidentDes(), TrialResidentActivitiesType.WorldBoss, APIUIWorldBossMain.WorldBossResidentActivitiePath, opInfo.startTime, opInfo.endTime, opInfo.closeTime, cfgMonster.Name, cfgWorldBossEvent.BackGroundImage_fullPath);
			_activityMap.set_Item(eventCfgId, trialResidentActivityData);
			OnActivityAdded?.Invoke(trialResidentActivityData);
		}
	}

	public WorldBossData GetPlayerWorldBossData(int operationsEventID)
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationsEventID, out var opEventData))
		{
			return opEventData.worldBossData;
		}
		return null;
	}

	private void TryRemoveActivity(int eventCfgId)
	{
		if (_activityMap.TryGetValue(eventCfgId, out var _))
		{
			_activityMap.Remove(eventCfgId);
			OnActivityRemoved?.Invoke(eventCfgId);
		}
	}

	public void NotifyOperationsEventData()
	{
	}

	public bool TryPrepareSettlementReturn(int eventCfgId)
	{
		if (eventCfgId <= 0)
		{
			LogGame.LogError($"世界Boss进入参数无效，eventCfgId = {eventCfgId}");
			return false;
		}
		if (_worldBossRequestInFlight || _hasPendingSettlementReturn)
		{
			return false;
		}
		ManagerCenter.UI.LockUIInput(6);
		_worldBossInputLockHeld = true;
		_worldBossRequestInFlight = true;
		_hasPendingSettlementReturn = true;
		_settlementEventCfgId = eventCfgId;
		return true;
	}

	public void CompleteChallengeRequest(bool keepSettlementReturn)
	{
		_worldBossRequestInFlight = false;
		if (!keepSettlementReturn)
		{
			ClearSettlementReturn();
		}
	}

	public void ClearSettlementReturn()
	{
		_worldBossRequestInFlight = false;
		_hasPendingSettlementReturn = false;
		_settlementEventCfgId = 0;
		if (_worldBossInputLockHeld)
		{
			_worldBossInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(6);
		}
	}

	private void OnWorldBossBattleViewStart(BattleEnterPOD battleEnterPOD)
	{
		if (battleEnterPOD != null && battleEnterPOD.battleType == BattleType.WorldBoss && _worldBossInputLockHeld)
		{
			_worldBossInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(6);
		}
	}

	public async UniTask RestoreSettlementUI(UD_UIWorldBossBattleSettlement settlementData)
	{
		_ = 2;
		try
		{
			await ManagerCenter.UI.ShowWindowAsync<UIWorldBossBattleSettlement>(settlementData);
			int eventCfgId = _settlementEventCfgId;
			if (eventCfgId <= 0)
			{
				LogGame.LogError($"世界Boss结算返回参数无效，eventCfgId = {eventCfgId}");
				return;
			}
			if (GetPlayerWorldBossData(eventCfgId) == null)
			{
				LogGame.LogWarning($"世界Boss活动已关闭或数据不存在，eventCfgId = {eventCfgId}");
				return;
			}
			await ManagerCenter.UI.ShowWindowAsync<UITrial>(UD_UITrial.NewFromPool().Sync(TrialTabEnumType.ResidentActivities, 0, 0, 0, eventCfgId));
			await ManagerCenter.UI.ShowWindowAsync<UIWorldBossMain>(UD_WorldBossMain.Create(eventCfgId));
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ClearSettlementReturn();
		}
	}

	public void OnWorldBossBattleEnd(BattleSettlementPOD battleSettlementPOD)
	{
		BattleWorldBossSettlementPOD battleWorldBossSettlementPOD = battleSettlementPOD?.battleWorldBossSettlementPOD;
		if (battleWorldBossSettlementPOD != null)
		{
			BattleSettlementData settlementData = BattleSettlementData.Parse(battleSettlementPOD);
			UIWorldBossBattleSettlement.WorldBossSettlementData worldBossSettlementData = UIWorldBossBattleSettlement.WorldBossSettlementData.Parse(battleWorldBossSettlementPOD);
			WorldBossData worldBossData = ((worldBossSettlementData.eventCfgId > 0) ? GetPlayerWorldBossData(worldBossSettlementData.eventCfgId) : null);
			worldBossSettlementData.SyncWorldBossData(worldBossData);
			if (battleWorldBossSettlementPOD != null && battleWorldBossSettlementPOD.newLevel > 0)
			{
				UpdateWorldBoss(battleWorldBossSettlementPOD.eventCfgId, battleWorldBossSettlementPOD.newLevel);
			}
			_settlementEventCfgId = worldBossSettlementData.eventCfgId;
			RestoreSettlementUI(UD_UIWorldBossBattleSettlement.Create(settlementData, worldBossSettlementData)).Forget();
		}
	}

	private void UpdateWorldBoss(int operationsEventID, int level)
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationsEventID, out var opEventData))
		{
			opEventData.worldBossData.level = level;
		}
	}

	public void ClearModule()
	{
		RemoveEventListener();
		_activityMap.Clear();
		_previousActiveIds.Clear();
		ClearSettlementReturn();
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
