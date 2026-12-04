using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class QuestModule : Singleton<QuestModule>, CNetQuest, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetPhaseRewardAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CNetQuest.GetPhaseRewardResultData> _003C_003Et__builder;

		public QuestModule _003C_003E4__this;

		public Dictionary<int, int> phases;

		private QuestModuleData _003CquestData_003E5__2;

		private UniTask<CNetQuest.GetPhaseRewardResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			QuestModule questModule = _003C_003E4__this;
			CNetQuest.GetPhaseRewardResultData result2;
			try
			{
				UniTask<CNetQuest.GetPhaseRewardResultData>.Awaiter awaiter;
				if (num != 0)
				{
					_003CquestData_003E5__2 = questModule.questModuleData;
					awaiter = NetCore.CS_getPhaseReward(phases).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetQuest.GetPhaseRewardResultData result = awaiter.GetResult();
				if (!result.IsSuccess || result.successPhasess == null || _003CquestData_003E5__2 == null || _003CquestData_003E5__2 != questModule.questModuleData)
				{
					result2 = result;
				}
				else
				{
					bool flag = false;
					Dictionary<int, int>.Enumerator enumerator = result.successPhasess.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator.Current;
							if (_003CquestData_003E5__2.currentQuests.TryGetValue(current.Key, out var value) && current.Value > value.rewardPhase)
							{
								value.rewardPhase = current.Value;
								flag = true;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (flag)
					{
						try
						{
							questModule.RefreshWorldCollectRedDot();
							MsgDispatcher.Broadcast(MsgEventType.QuestPhaseRewardChanged);
						}
						catch (Exception e)
						{
							LogGame.LogException(e);
						}
					}
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CquestData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CquestData_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckAndSetTrackQuest_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<QuestTrackResultType> _003C_003Et__builder;

		public bool isAdd;

		public int questCid;

		private bool _003CisReplaceNonMainQuest_003E5__2;

		private UniTask<CNetQuest.SetTrackQuestResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			QuestTrackResultType result;
			try
			{
				try
				{
					UniTask<CNetQuest.SetTrackQuestResultData>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011f;
					}
					_003CisReplaceNonMainQuest_003E5__2 = false;
					if (!isAdd)
					{
						goto IL_00b7;
					}
					CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
					if (cfgQuest.IsTraceable)
					{
						List<int>.Enumerator enumerator = GameDataCenter.PlayerData.quest.trackQuestCids.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								if (current != questCid)
								{
									if (cfgQuest.Type != QuestType.Main && TableCenter.quest.Get(current).Type != QuestType.Main)
									{
										_003CisReplaceNonMainQuest_003E5__2 = true;
										break;
									}
									continue;
								}
								result = QuestTrackResultType.ConditionFail;
								goto end_IL_000a;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						goto IL_00b7;
					}
					result = QuestTrackResultType.ConditionFail;
					goto end_IL_000a;
					IL_011f:
					CNetQuest.SetTrackQuestResultData result2 = awaiter.GetResult();
					if (_003CisReplaceNonMainQuest_003E5__2)
					{
						NoticeModule.ShowNoticeNoCall(20141);
					}
					result = ((!result2.IsSuccess) ? QuestTrackResultType.NetFail : QuestTrackResultType.Success);
					goto end_IL_000a;
					IL_00b7:
					awaiter = NetCore.CS_setTrackQuest(questCid, isAdd).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_011f;
					end_IL_000a:;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					result = QuestTrackResultType.Error;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Func<int, QuestStatusAll> _getQuestStatus;

	private QuestModuleData questModuleData => GameDataCenter.PlayerData?.quest;

	public static CNetQuest NetCore => Singleton<QuestModule>.Instance;

	private QuestModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		QuestModuleData quest = new QuestModuleData(playerPOD.quests, playerPOD.committedQuestList, playerPOD.givenUpQuestList, playerPOD.trackQuestCids);
		GameDataCenter.PlayerData.quest = quest;
		foreach (QuestPOD quest2 in playerPOD.quests)
		{
			PODPool<QuestPOD>.Put(quest2);
		}
		playerPOD.quests.Clear();
		_getQuestStatus = GetQuestStatus;
		Singleton<QuestDisplayModule>.Instance.InitModule();
		GameDataCenter.PlayerData.phasingLayer = new PlayerPhasingLayerData();
		GameDataCenter.PlayerData.phasingLayer.RefreshPhasingLayer();
		GameDataCenter.onInitComplete = (Action)Delegate.Combine(GameDataCenter.onInitComplete, new Action(RefreshWorldCollectRedDot));
	}

	public void ClearModule()
	{
		GameDataCenter.onInitComplete = (Action)Delegate.Remove(GameDataCenter.onInitComplete, new Action(RefreshWorldCollectRedDot));
		QuestModuleData quest = GameDataCenter.PlayerData.quest;
		GameDataCenter.PlayerData.quest = null;
		quest?.Clear();
		Singleton<QuestDisplayModule>.Instance.ClearModule();
	}

	private void RefreshWorldCollectRedDot()
	{
		List<CfgQuestPhase> list = ListPool<CfgQuestPhase>.Get();
		Dictionary<int, int> dictionary = DictionaryPool<int, int>.Get();
		try
		{
			bool flag = false;
			foreach (CfgWorld data in TableCenter.world.DataList)
			{
				APIUIWorldCollect.FillWorldClaimablePhases(data, list, dictionary);
				if (dictionary.Count > 0)
				{
					flag = true;
					break;
				}
			}
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.CollectItem, flag ? 1 : 0);
		}
		finally
		{
			ListPool<CfgQuestPhase>.Put(list);
			DictionaryPool<int, int>.Put(dictionary);
		}
	}

	ISession CNetQuest.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetQuest.SC_notifyAcceptQuest(ISession session, List<QuestPOD> questList)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (QuestPOD quest in questList)
		{
			bool flag3 = questModuleData.currentQuests.TryGetValue(quest.cid, out var value) && value.status == QuestStatus.Accepted;
			flag |= flag3 != (quest.status == QuestStatus.Accepted);
			questModuleData.UpdateCurrentQuest(quest, out var isAdd);
			if (isAdd)
			{
				int parent = Singleton<QuestModule>.Instance.GetParent(quest.cid);
				if (!flag2 && parent != 0)
				{
					flag2 = questModuleData.trackQuestCids.Contains(parent);
				}
			}
		}
		GameDataCenter.PlayerData.phasingLayer.RefreshPhasingLayer();
		RefreshWorldCollectRedDot();
		Singleton<QuestDisplayModule>.Instance.ShowDisplayQueueOnQuestAdd(questList).Forget();
		if (flag)
		{
			MsgDispatcher.Broadcast(MsgEventType.QuestAcceptedSetChanged);
		}
		MsgDispatcher.Broadcast(MsgEventType.QuestAdd, questList);
		if (flag2)
		{
			Singleton<Level2SysMsgSyncManager>.Instance.BroadcastSysMsg(MsgEventType.QuestTrackUpdate);
		}
		foreach (QuestPOD quest2 in questList)
		{
			PODPool<QuestPOD>.Put(quest2);
		}
	}

	void CNetQuest.SC_notifyUpdateQuest(ISession session, QuestPOD questPOD)
	{
		bool num = questModuleData.currentQuests.TryGetValue(questPOD.cid, out var value) && value.status == QuestStatus.Accepted;
		questModuleData.UpdateCurrentQuest(questPOD, out var _);
		RefreshWorldCollectRedDot();
		if (num != (questPOD.status == QuestStatus.Accepted))
		{
			MsgDispatcher.Broadcast(MsgEventType.QuestAcceptedSetChanged);
		}
		MsgDispatcher.Broadcast(MsgEventType.QuestStateChange, questPOD);
	}

	void CNetQuest.SC_notifyCommitQuest(ISession session, List<int> cids, List<ItemShowPOD> awards, QuestCommitOp op)
	{
		Singleton<QuestDisplayModule>.Instance.ShowDisplayQueueOnQuestCommit(cids, awards, op).Forget();
	}

	void CNetQuest.SC_notifyCommittedQuestList(ISession session, List<int> cids, bool remove)
	{
		bool flag = false;
		foreach (int cid in cids)
		{
			questModuleData.OnCommittedQuestChanged(cid, !remove);
			if (!remove)
			{
				int parent = Singleton<QuestModule>.Instance.GetParent(cid);
				if (!flag && parent != 0)
				{
					flag = questModuleData.trackQuestCids.Contains(parent);
				}
			}
		}
		GameDataCenter.PlayerData.phasingLayer.RefreshPhasingLayer();
		RefreshWorldCollectRedDot();
		if (!remove)
		{
			MsgDispatcher.Broadcast(MsgEventType.QuestCommit, cids);
		}
		if (flag)
		{
			Singleton<Level2SysMsgSyncManager>.Instance.BroadcastSysMsg(MsgEventType.QuestTrackUpdate);
		}
	}

	void CNetQuest.SC_notifyRemoveQuest(ISession session, List<int> cids)
	{
		bool flag = false;
		foreach (int cid in cids)
		{
			flag |= questModuleData.currentQuests.TryGetValue(cid, out var value) && value.status == QuestStatus.Accepted;
			questModuleData.OnRemoveCurrentQuest(cid);
		}
		RefreshWorldCollectRedDot();
		if (flag)
		{
			MsgDispatcher.Broadcast(MsgEventType.QuestAcceptedSetChanged);
		}
	}

	void CNetQuest.SC_notifyGivenUpQuestList(ISession session, List<int> cids, bool remove)
	{
		foreach (int cid in cids)
		{
			questModuleData.OnGivenUpQuestChanged(cid, !remove);
		}
		GameDataCenter.PlayerData.phasingLayer.RefreshPhasingLayer();
		RefreshWorldCollectRedDot();
		MsgDispatcher.Broadcast(MsgEventType.QuestGiveUp);
	}

	void CNetQuest.SC_notifyTrackQuest(ISession session, int cid, bool add)
	{
		questModuleData.UpdateTrackQuest(cid, add);
		Singleton<Level2SysMsgSyncManager>.Instance.BroadcastSysMsg(MsgEventType.QuestTrackUpdate);
		MsgDispatcher.Broadcast(MsgEventType.QuestStartOrStopTrack, cid, add);
	}

	[AsyncStateMachine(typeof(_003CGetPhaseRewardAsync_003Ed__17))]
	public UniTask<CNetQuest.GetPhaseRewardResultData> GetPhaseRewardAsync(Dictionary<int, int> phases)
	{
		_003CGetPhaseRewardAsync_003Ed__17 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<CNetQuest.GetPhaseRewardResultData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.phases = phases;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckAndSetTrackQuest_003Ed__18))]
	public UniTask<QuestTrackResultType> CheckAndSetTrackQuest(int questCid, bool isAdd, bool notNotifyOnConditionCheckFail = false)
	{
		_003CCheckAndSetTrackQuest_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<QuestTrackResultType>.Create();
		stateMachine.questCid = questCid;
		stateMachine.isAdd = isAdd;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public QuestStatusAll GetQuestStatus(int cid)
	{
		if (questModuleData.currentQuests.TryGetValue(cid, out var value))
		{
			return (QuestStatusAll)value.status;
		}
		if (questModuleData.committedQuests.Contains(cid))
		{
			return QuestStatusAll.Committed;
		}
		if (questModuleData.givenUpQuests.Contains(cid))
		{
			return QuestStatusAll.GivenUp;
		}
		return QuestStatusAll.NotYetAccepted;
	}

	public bool IsTrackingQuest(int cid)
	{
		return questModuleData.trackQuestCids.Contains(cid);
	}

	public bool IsAcceptable(int questCid, TViewEntity curEntity = null)
	{
		if (GetQuestStatus(questCid) != QuestStatusAll.NotYetAccepted)
		{
			return false;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		if (cfgQuest == null)
		{
			return false;
		}
		if (cfgQuest.AcceptMode != 1)
		{
			return false;
		}
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(cfgQuest.FunctionOpen))
		{
			return false;
		}
		if (cfgQuest.PreQuest > 0 && !questModuleData.committedQuests.Contains(cfgQuest.PreQuest))
		{
			return false;
		}
		if (!(Singleton<GameplayAreaManager>.Instance.curArea is IGameplaySceneArea gameplaySceneArea))
		{
			LogGame.LogError($"当前模块{Singleton<GameplayAreaManager>.Instance.curArea.areaType}不支持条件判断");
			return false;
		}
		return gameplaySceneArea.CheckCondition(cfgQuest.ManualCondition, curEntity).Item1;
	}

	public void GetDisplayTrackingQuestsIncludeChildren(List<(int, CfgQuest)> result)
	{
		QuestShareUtil.GetProcessingQuestInChildren(GameDataCenter.PlayerData.quest.trackQuestCids, result, _getQuestStatus);
	}

	public void GetProcessingChildQuest(int mainQuestCid, List<int> result, out int lastIfNoResult)
	{
		lastIfNoResult = 0;
		if (result == null || result.Count > 0)
		{
			LogGame.LogError("参数result不合法。");
			return;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(mainQuestCid);
		if (cfgQuest.ChildQuests.Count == 0)
		{
			result.Add(mainQuestCid);
			return;
		}
		QuestProcessMode processMode = cfgQuest.GetProcessMode();
		for (int i = 0; i < cfgQuest.ChildQuests.Count; i++)
		{
			int num = cfgQuest.ChildQuests.get_Item(i);
			if (GetQuestStatus(num) == QuestStatusAll.Accepted)
			{
				result.Add(num);
				if (processMode == QuestProcessMode.Serial)
				{
					return;
				}
			}
		}
		if (processMode != QuestProcessMode.Serial || result.Count != 0)
		{
			return;
		}
		for (int j = 0; j < cfgQuest.ChildQuests.Count; j++)
		{
			int num2 = cfgQuest.ChildQuests.get_Item(j);
			if (GetQuestStatus(num2) != QuestStatusAll.NotYetAccepted)
			{
				lastIfNoResult = num2;
			}
		}
	}

	public int GetTargetProgress(int questCid)
	{
		if (questModuleData.currentQuests.TryGetValue(questCid, out var value))
		{
			return value.progress;
		}
		if (questModuleData.committedQuests.Contains(questCid))
		{
			return TableCenter.quest.Get(questCid).TargetNum;
		}
		return 0;
	}

	public int GetParent(int cid)
	{
		return CfgQuestCache.GetParent(cid);
	}

	public bool GetUIQuestTabRedDot(int tabIndex)
	{
		int[] array = APIUIQuest.TabTypes[tabIndex];
		foreach (QuestData currentQuest in questModuleData.currentQuests)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
			if (!cfgQuest.IsHide && Array.IndexOf(array, (int)cfgQuest.Type) != -1 && currentQuest.status == QuestStatus.Finished)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAnyCanFailQuestProcessingNormally()
	{
		foreach (QuestData currentQuest in questModuleData.currentQuests)
		{
			if (currentQuest.status == QuestStatus.Accepted && TableCenter.quest.Get(currentQuest.cid).CanFail)
			{
				return true;
			}
		}
		return false;
	}

	public void TeleportAndRetryQuest(int questCid)
	{
		InnerTeleportAndRetryQuest(questCid).Forget();
	}

	private async UniTaskVoid InnerTeleportAndRetryQuest(int questCid)
	{
		if (await NoticeModule.ShowNotice(20143) != NoticeResultType.Confirm)
		{
			return;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		int num = 0;
		int num2 = 0;
		if (cfgQuest.FaildReTryEntity.Count == 2)
		{
			num = cfgQuest.FaildReTryEntity.get_Item(0);
			num2 = cfgQuest.FaildReTryEntity.get_Item(1);
		}
		if (num != 0 && num2 != 0)
		{
			if (await GameScenePlayUtil.TeleportInGame(num, num2) && !Singleton<GameplayAreaManager>.Instance.isOutOfGame)
			{
				NetCore.CS_retryQuest(questCid).Forget();
			}
		}
		else
		{
			LogGame.LogError($"cfgQuest.FaildReTryEntity 不合法，传送并重置任务失败。questCid：{questCid}");
		}
	}

	public static bool IsYeild2HigherPriorityLayer(int targetQuestCid)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(targetQuestCid);
		if (cfgQuest.PrivateEntityLayer.Count == 0)
		{
			return false;
		}
		foreach (QuestData currentQuest in GameDataCenter.PlayerData.quest.currentQuests)
		{
			CfgQuest cfgQuest2 = TableCenter.quest.Get(currentQuest.cid);
			if (cfgQuest2.PrivateEntityLayer.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < cfgQuest.PrivateEntityLayer.Count; i++)
			{
				int num = cfgQuest.PrivateEntityLayer.get_Item(i);
				for (int j = 0; j < cfgQuest2.PrivateEntityLayer.Count; j++)
				{
					if (cfgQuest2.PrivateEntityLayer.get_Item(j) == num && cfgQuest2.EntityLayerPriority.get_Item(j) < cfgQuest.EntityLayerPriority.get_Item(i))
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
