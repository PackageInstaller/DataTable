using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicQuestModule
{
	private readonly ListPoolImpl<LogicQuestData> questListPool = new ListPoolImpl<LogicQuestData>(2);

	private readonly ListPoolImpl<int> questFailListPool = new ListPoolImpl<int>(2);

	public static LogicQuestModule Instance { get; } = new LogicQuestModule();

	public void SyncEvent_UpdateQuest(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		try
		{
			bool flag = false;
			foreach (QuestPOD quest in eventPod.quests)
			{
				if (logicPlayer.currentQuests.TryGetValue(quest.cid, out var value))
				{
					value.SyncData(quest);
					continue;
				}
				value = LogicQuestData.CreateFromPOD(quest);
				logicPlayer.currentQuests.Add(value.cid, value);
				int parent = CfgQuestCache.GetParent(value.cid);
				if (!flag && parent != 0)
				{
					flag = logicPlayer.trackQuestCids.Contains(parent);
				}
			}
			logicPlayer.levelPlayer.region.OnQuestChange(logicPlayer.levelPlayer);
			if (flag)
			{
				OnTrackChanged(logicPlayer);
			}
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
	}

	public void SyncEvent_UpdateProgress(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (KeyValuePair<int, int> dicParam in eventPod.dicParams)
		{
			if (logicPlayer.currentQuests.TryGetValue(dicParam.Key, out var value))
			{
				value.progress = dicParam.Value;
			}
		}
	}

	public void SyncEvent_DelQuest(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (int intParam in eventPod.intParams)
		{
			logicPlayer.currentQuests.Remove(intParam);
		}
		logicPlayer.levelPlayer.region.OnQuestChange(logicPlayer.levelPlayer);
	}

	public void SyncEvent_AddCommittedQuests(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		bool flag = false;
		foreach (var (num3, value) in eventPod.dicParams)
		{
			logicPlayer.committedQuests.set_Item(num3, value);
			int parent = CfgQuestCache.GetParent(num3);
			if (!flag && parent != 0)
			{
				flag = logicPlayer.trackQuestCids.Contains(parent);
			}
		}
		logicPlayer.levelPlayer.region.OnQuestChange(logicPlayer.levelPlayer);
		if (flag)
		{
			OnTrackChanged(logicPlayer);
		}
	}

	public void SyncEvent_DelCommittedQuests(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (int intParam in eventPod.intParams)
		{
			logicPlayer.committedQuests.Remove(intParam);
		}
		logicPlayer.levelPlayer.region.OnQuestChange(logicPlayer.levelPlayer);
	}

	public void SyncEvent_AddGivenUpQuests(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (int intParam in eventPod.intParams)
		{
			logicPlayer.givenUpQuests.Add(intParam);
		}
		logicPlayer.levelPlayer.region.OnQuestChange(logicPlayer.levelPlayer);
	}

	public void SyncEvent_DelGivenUpQuests(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (int intParam in eventPod.intParams)
		{
			logicPlayer.givenUpQuests.Remove(intParam);
		}
		logicPlayer.levelPlayer.region.OnQuestChange(logicPlayer.levelPlayer);
	}

	public void SyncEvent_UpdateTrackQuest(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		int item = eventPod.intParams.get_Item(0);
		if (eventPod.intParams.get_Item(1) == 1)
		{
			if (!logicPlayer.trackQuestCids.Contains(item))
			{
				logicPlayer.trackQuestCids.Add(item);
			}
		}
		else
		{
			logicPlayer.trackQuestCids.Remove(item);
		}
		OnTrackChanged(logicPlayer);
	}

	private void OnTrackChanged(LogicPlayer logicPlayer)
	{
		logicPlayer.levelPlayer.RefreshTrackQuestEntityAndForceRefreshAOI();
		logicPlayer.levelPlayer.region.NotifySystemMessage(logicPlayer.levelPlayer, LogicSimulateSysMsgType.QuestTrackUpdate);
	}

	public bool AcceptQuest(LogicPlayer logicPlayer, int questCid)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		if (cfgQuest == null)
		{
			return false;
		}
		if (logicPlayer.currentQuests.ContainsKey(questCid))
		{
			return false;
		}
		if (!cfgQuest.IsRepeat && (logicPlayer.committedQuests.ContainsKey(questCid) || logicPlayer.givenUpQuests.Contains(questCid)))
		{
			return false;
		}
		LogicQuestData value = null;
		if (TableCenter.quest.child2ParentMap.TryGetValue(questCid, out var value2) && !logicPlayer.currentQuests.TryGetValue(value2, out value))
		{
			return false;
		}
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.AcceptQuest
		};
		dataSyncEventPOD.intParams.Add(questCid);
		LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD);
		return true;
	}

	public void SetFinished(LogicPlayer player, LogicQuestData questData)
	{
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.SetQuestFinish
		};
		dataSyncEventPOD.intParams.Add(questData.cid);
		LogicDataSyncModule.Instance.Push(player, dataSyncEventPOD);
	}

	public void SetFailed(LogicPlayer player, LogicQuestData questData)
	{
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.SetQuestFail
		};
		dataSyncEventPOD.intParams.Add(questData.cid);
		LogicDataSyncModule.Instance.Push(player, dataSyncEventPOD);
	}

	public void SetAllFailed(LogicPlayer player)
	{
		List<int> list = questFailListPool.Get();
		foreach (var (item, logicQuestData2) in player.currentQuests)
		{
			if (logicQuestData2.cfg.CanFail)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
			{
				type = DataSyncType.SetQuestFail
			};
			foreach (int item2 in list)
			{
				dataSyncEventPOD.intParams.Add(item2);
			}
			LogicDataSyncModule.Instance.Push(player, dataSyncEventPOD);
		}
		questFailListPool.Put(list);
	}

	public void TargetListen(LogicPlayer logicPlayer, QuestTargetType targetType, IList<int> targetParams, int num = 1)
	{
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.QuestTargetListen
		};
		dataSyncEventPOD.intParams.Add(num);
		dataSyncEventPOD.intParams.Add((int)targetType);
		dataSyncEventPOD.intParams.AddRange(targetParams);
		LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD);
	}

	public bool IsAcceptable(LogicPlayer logicPlayer, int questCid, LevelEntity curEntity = null)
	{
		if (logicPlayer.currentQuests.ContainsKey(questCid))
		{
			return false;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		if (cfgQuest == null)
		{
			return false;
		}
		if (!cfgQuest.IsRepeat && (logicPlayer.committedQuests.ContainsKey(questCid) || logicPlayer.givenUpQuests.Contains(questCid)))
		{
			return false;
		}
		if (cfgQuest.AcceptMode != 1)
		{
			return false;
		}
		if (cfgQuest.FunctionOpen > 0 && !logicPlayer.functionTypeList.Contains(cfgQuest.FunctionOpen))
		{
			return false;
		}
		if (cfgQuest.PreQuest > 0 && !logicPlayer.committedQuests.ContainsKey(cfgQuest.PreQuest))
		{
			return false;
		}
		return ConditionLevelLogicUtil.Check(cfgQuest.ManualCondition, logicPlayer.levelPlayer.region, logicPlayer.levelPlayer, curEntity).Item1;
	}

	private void GetAllChildQuests(CfgQuest questCfg, List<CfgQuest> outList)
	{
		for (int i = 0; i < questCfg.ChildQuests.Count; i++)
		{
			int key = questCfg.ChildQuests.get_Item(i);
			CfgQuest cfgQuest = TableCenter.quest.Get(key);
			outList.Add(cfgQuest);
			if (cfgQuest.ChildQuests.Count > 0)
			{
				GetAllChildQuests(cfgQuest, outList);
			}
		}
	}
}
