using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicDataSyncModule
{
	private readonly Dictionary<DataSyncType, Delegate> handlerDic = new Dictionary<DataSyncType, Delegate>();

	public static LogicDataSyncModule Instance { get; } = new LogicDataSyncModule();

	internal bool HasGameRoute
	{
		get
		{
			if (LogicHelper.Router != null)
			{
				return LogicHelper.Router != NullProtocolRouter.Inst;
			}
			return false;
		}
	}

	private LogicDataSyncModule()
	{
	}

	public void RegisterHandler(DataSyncType type, Action<DataSyncEventPOD> action)
	{
		handlerDic.Add(type, action);
	}

	public void RegisterHandler(DataSyncType type, Action<LogicPlayer, DataSyncEventPOD> action)
	{
		handlerDic.Add(type, action);
	}

	public void Push(LogicPlayer logicPlayer, DataSyncEventPOD update)
	{
		update.pid = logicPlayer.id;
		update.levelId = logicPlayer.playData.levelId;
		Push(logicPlayer.gameServerId, update);
	}

	public void Push(LogicPlayer logicPlayer, List<DataSyncEventPOD> updates)
	{
		foreach (DataSyncEventPOD update in updates)
		{
			update.pid = logicPlayer.id;
			update.levelId = logicPlayer.playData.levelId;
		}
		Push(logicPlayer.gameServerId, updates);
	}

	public void Push(string gameServerId, DataSyncEventPOD update)
	{
		update.gameServerId = gameServerId;
		update.logicServerId = LogicHelper.LogicServerId;
		(Singleton<SLevelLogicModule>.Instance.GetLevel(update.levelId) ?? throw new InvalidOperationException($"同步事件找不到所属关卡：levelId={update.levelId}, pid={update.pid}, type={update.type}")).EnqueueDataSyncEvent(update);
	}

	public void Push(string gameServerId, List<DataSyncEventPOD> updates)
	{
		foreach (DataSyncEventPOD update in updates)
		{
			Push(gameServerId, update);
		}
	}

	internal void SendToGame(DataSyncEventPOD update)
	{
		if (!HasGameRoute)
		{
			throw new InvalidOperationException("同步事件发送失败：游戏服路由不可用。");
		}
		LogicHelper.Router.SendToGame(update.gameServerId, update);
	}

	public void OnSyncDataEvent(DataSyncEventPOD eventPod)
	{
		if (!handlerDic.TryGetValue(eventPod.type, out var value))
		{
			LogicLog.LogWarning("unsupported data event type: " + eventPod.type);
			return;
		}
		try
		{
			ProcessEvent(value, eventPod);
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
			LogicLog.LogWarning($"process event caught exception, event type:{eventPod.type}, pid: {eventPod.pid}");
		}
	}

	private static void ProcessEvent(Delegate objAction, DataSyncEventPOD eventPod)
	{
		if (objAction is Action<DataSyncEventPOD> action)
		{
			action(eventPod);
			return;
		}
		Action<LogicPlayer, DataSyncEventPOD> action2 = (Action<LogicPlayer, DataSyncEventPOD>)objAction;
		LogicPlayer playerData = Singleton<SLevelLogicModule>.Instance.GetPlayerData(eventPod.pid);
		if (playerData != null && playerData.playData.reason == ConnectLogicReason.TryEnterLevel)
		{
			action2(playerData, eventPod);
		}
	}

	public void Init()
	{
		LogicItemModule instance = LogicItemModule.Instance;
		RegisterHandler(DataSyncType.AddItem, instance.SyncEvent_AddItem);
		RegisterHandler(DataSyncType.CostItem, instance.SyncEvent_CostItem);
		RegisterHandler(DataSyncType.DelItem, instance.SyncEvent_DelItem);
		RegisterHandler(DataSyncType.AddBasicItem, instance.SyncEvent_AddBasicItem);
		RegisterHandler(DataSyncType.CostBasicItem, instance.SyncEvent_CostBasicItem);
		RegisterHandler(DataSyncType.IncItemDebts, instance.SyncEvent_IncItemDebts);
		RegisterHandler(DataSyncType.DecItemDebts, instance.SyncEvent_DecItemDebts);
		RegisterHandler(DataSyncType.UpdateItems, instance.SyncEvent_UpdateItems);
		RegisterHandler(DataSyncType.UpdateItemCdInfo, instance.SyncEvent_UpdateItemCdInfo);
		RegisterHandler(DataSyncType.UseItem, instance.SyncEvent_UseItem);
		RegisterHandler(DataSyncType.UseEffectItem, instance.SyncEvent_UseEffectItem);
		RegisterHandler(DataSyncType.UpdateQuickBarItem, instance.SyncEvent_UpdateQuickBarItem);
		LogicPlayerModule instance2 = LogicPlayerModule.Instance;
		RegisterHandler(DataSyncType.UpdatePlayerInfo, instance2.SyncEvent_UpdatePlayerInfo);
		RegisterHandler(DataSyncType.RemoveParams, instance2.SyncEvent_RemovePlayerParams);
		RegisterHandler(DataSyncType.UpdateParams, instance2.SyncEvent_UpdatePlayerParams);
		RegisterHandler(DataSyncType.AddFunctionType, instance2.SyncEvent_AddFunctionType);
		LogicPlayerModule instance3 = LogicPlayerModule.Instance;
		RegisterHandler(DataSyncType.UpdateHeroes, instance3.SyncEvent_UpdateHeroes);
		RegisterHandler(DataSyncType.UpdateFormation, instance3.SyncEvent_UpdateFormation);
		RegisterHandler(DataSyncType.AddPet, instance3.SyncEvent_AddPet);
		RegisterHandler(DataSyncType.UpdatePet, instance3.SyncEvent_UpdatePet);
		RegisterHandler(DataSyncType.RemovePet, instance3.SyncEvent_RemovePet);
		LogicQuestModule instance4 = LogicQuestModule.Instance;
		RegisterHandler(DataSyncType.UpdateQuest, instance4.SyncEvent_UpdateQuest);
		RegisterHandler(DataSyncType.UpdateQuestProgress, instance4.SyncEvent_UpdateProgress);
		RegisterHandler(DataSyncType.DelQuest, instance4.SyncEvent_DelQuest);
		RegisterHandler(DataSyncType.AddCommittedQuests, instance4.SyncEvent_AddCommittedQuests);
		RegisterHandler(DataSyncType.DelCommittedQuests, instance4.SyncEvent_DelCommittedQuests);
		RegisterHandler(DataSyncType.AddGivenUpQuests, instance4.SyncEvent_AddGivenUpQuests);
		RegisterHandler(DataSyncType.DelGivenUpQuests, instance4.SyncEvent_DelGivenUpQuests);
		RegisterHandler(DataSyncType.UpdateTrackQuest, instance4.SyncEvent_UpdateTrackQuest);
	}

	public void Clear()
	{
		handlerDic.Clear();
	}
}
