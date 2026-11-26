using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class JourneyStore : BaseStore
{
	private class ClaimPredictionBackup
	{
		public int journeyId;

		public JourneyTaskState journeyState;

		public List<int> claimedTargetIds = new List<int>();
	}

	public class JourneyTaskSortComparer : IComparer<int>
	{
		private readonly JourneyStore m_module;

		public JourneyTaskSortComparer(JourneyStore module)
		{
			m_module = module;
		}

		public int Compare(int jTaskAId, int jTaskBId)
		{
			if (jTaskAId == jTaskBId)
			{
				return 0;
			}
			TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(jTaskAId);
			TDJourneyTask data2 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(jTaskBId);
			JourneyTaskState journeyTaskState = m_module.GetJourneyTaskState(jTaskAId);
			JourneyTaskState journeyTaskState2 = m_module.GetJourneyTaskState(jTaskBId);
			int journeyTaskSortValue = m_module.GetJourneyTaskSortValue(journeyTaskState);
			int journeyTaskSortValue2 = m_module.GetJourneyTaskSortValue(journeyTaskState2);
			if (journeyTaskSortValue != journeyTaskSortValue2)
			{
				if (journeyTaskSortValue <= journeyTaskSortValue2)
				{
					return 1;
				}
				return -1;
			}
			int num = data.order.CompareTo(data2.order);
			if (num != 0)
			{
				return num;
			}
			return jTaskAId.CompareTo(jTaskBId);
		}
	}

	private const string THREECLASSICPLAYABLESTR = "ITEM_TYPE_441_PET_ITEM_RELATION";

	private const int THREECLASSICPLAYABLEID = 60001;

	private Dictionary<int, string> qiBoPaths = new Dictionary<int, string>
	{
		{ 500244, "UI/Icon/JourneyItem/tex_journey_icon_09" },
		{ 500245, "UI/Icon/JourneyItem/tex_journey_icon_08" },
		{ 500246, "UI/Icon/JourneyItem/tex_journey_icon_07" },
		{ 500261, "UI/Icon/JourneyItem/tex_journey_icon_12" },
		{ 500262, "UI/Icon/JourneyItem/tex_journey_icon_11" },
		{ 500263, "UI/Icon/JourneyItem/tex_journey_icon_10" },
		{ 500258, "UI/Icon/JourneyItem/tex_journey_icon_15" },
		{ 500259, "UI/Icon/JourneyItem/tex_journey_icon_14" },
		{ 500260, "UI/Icon/JourneyItem/tex_journey_icon_13" }
	};

	private List<int> tempQiboLevel = new List<int>();

	private List<int> tabIds = new List<int>();

	private Dictionary<int, JourneyData> journeyDatas = new Dictionary<int, JourneyData>();

	private Dictionary<int, JourneyDataTarget> journeyDataTargets = new Dictionary<int, JourneyDataTarget>();

	private Dictionary<int, JourneyData> recommadjourneyDatas = new Dictionary<int, JourneyData>();

	private Dictionary<int, List<int>> chapters2Journey = new Dictionary<int, List<int>>();

	private Dictionary<int, int> chapters2JourneyItemCount = new Dictionary<int, int>();

	private Dictionary<int, int> target2Journey = new Dictionary<int, int>();

	private Dictionary<int, int> chapter2Tab = new Dictionary<int, int>();

	private List<int> unnecessaryRecommandJourneyTaskId = new List<int>();

	private int firstNecessaryJourneyId = -1;

	private Dictionary<int, int> QiboSelected = new Dictionary<int, int>();

	private int maxPointVal;

	private int bigRewardItem;

	private Dictionary<int, List<int>> uiTab2UnlockChapters = new Dictionary<int, List<int>>();

	private Dictionary<int, List<JourneyItem>> uiChapter2Journey = new Dictionary<int, List<JourneyItem>>();

	private List<int> unlockTabIds = new List<int>();

	private HashSet<int> necessaryIdLoopErrorCheck = new HashSet<int>();

	private bool isRecommad;

	private int isUnlockPageOpened = -1;

	private JourneyStarState hasCompleteBigReward;

	private List<JourneyItem> newPlayerNecessaryJourneyTasks = new List<JourneyItem>();

	private List<JourneyItem> newPlayerUnNecssaryJourneyTasks = new List<JourneyItem>();

	private HashSet<int> tempDirtyChapters = new HashSet<int>();

	private HashSet<int> tempDirtyJourneys = new HashSet<int>();

	private int[] tempbits = new int[32];

	private List<int> pointRewarded = new List<int>();

	private int curPointVal;

	private HashSet<int> completeJourneyTaskIds = new HashSet<int>();

	private List<int> rewardingJourney = new List<int>();

	private List<int> completedJourney = new List<int>();

	private int finalGetSoulEssenceId = -1;

	private List<int> tempDirtyUnlockJourney = new List<int>();

	private List<int> taskWaitList = new List<int>();

	private List<TaskWaitCheck> taskWaitChecks = new List<TaskWaitCheck>();

	private SCJourneySync taskWaitRspData;

	private int taskWaitNewCurrentTraceJourneyTargetId = -1;

	private int _currentTraceJourneyTargetId = -1;

	private TDJourneyTaskTarget _currentTraceJourneyTarget;

	public bool isLimit;

	private int currentShowTraceJourneyTargetId = -1;

	private int lastTraceTargetId = -1;

	private bool m_ClientCancelTraceReq;

	private bool m_ClientSetTraceReq;

	private bool _init;

	private const int TASK_WAIT_CONDITION_TYPE = 12045;

	private int choosePetId = -1;

	private JourneyTaskSortComparer m_journeyTaskSortComparer;

	private bool bRedDotsInited;

	private Dictionary<int, string> journeyTab2NormalReddotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> journeyTab2NewReddotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> journeyTask2ReddotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> journeyTask2NewReddotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> journeyParallelTarget2ReddotNameCache = new Dictionary<int, string>();

	private Dictionary<int, string> journeyParallelTarget2NewReddotNameCache = new Dictionary<int, string>();

	private Dictionary<string, int> normalReddotNameCache2journeyTab = new Dictionary<string, int>();

	private Dictionary<string, int> newReddotNameCache2journeyTab = new Dictionary<string, int>();

	private Dictionary<string, int> reddotNameCache2JourneyTask = new Dictionary<string, int>();

	private Dictionary<string, int> newReddotNameCache2JourneyTask = new Dictionary<string, int>();

	private Dictionary<string, int> reddotNameCache2JourneyParallelTarget = new Dictionary<string, int>();

	private Dictionary<string, int> newReddotNameCache2JourneyParallelTarget = new Dictionary<string, int>();

	private string REWARDREDDOTSTR = "journey_rewardStr";

	public int currentTraceJourneyTargetId
	{
		get
		{
			return _currentTraceJourneyTargetId;
		}
		private set
		{
			if (value != _currentTraceJourneyTargetId)
			{
				_currentTraceJourneyTargetId = value;
				_currentTraceJourneyTarget = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(_currentTraceJourneyTargetId);
				isLimit = !AzurWorld.JourneyMgr.CheckTraceCondition(_currentTraceJourneyTarget, out var _);
			}
		}
	}

	public void SetTraceJourneyTask(int journeyTaskId, OnNetMsgCallback callback = null)
	{
		m_ClientSetTraceReq = true;
		AzurWorld.JourneyMgr.ReqJourneySetTrace(journeyTaskId, isTrace: true, (int errorCode, object data) =>
		{
			if (errorCode != 0)
			{
				m_ClientSetTraceReq = false;
			}
			callback?.Invoke(errorCode, data);
		});
	}

	public void CancelTraceJourneyTask(OnNetMsgCallback callback = null)
	{
		if (!TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(currentTraceJourneyTargetId))
		{
			return;
		}
		m_ClientCancelTraceReq = true;
		AzurWorld.JourneyMgr.ReqJourneySetTrace(currentTraceJourneyTargetId, isTrace: false, (int errorCode, object data) =>
		{
			if (errorCode != 0)
			{
				m_ClientCancelTraceReq = false;
			}
			callback?.Invoke(errorCode, data);
		});
	}

	public void ReqAllCurrentPointReward(OnNetMsgCallback callback = null)
	{
		AzurWorld.JourneyMgr.ReqJourneyReceivePointReward(callback);
	}

	public void GetAllCurrentJourneyTaskReward(List<int> allJourneyIds, OnNetMsgCallback callback = null, bool notShowRewardPage = false)
	{
		AzurWorld.JourneyMgr.ReqFinishedJourneyReceiveReward(allJourneyIds, callback, notShowRewardPage);
	}

	public void GetJourneySpecialReward(List<int> param, OnNetMsgCallback callback = null)
	{
		AzurWorld.JourneyMgr.ReqJourneySpecialReward(param, callback);
	}

	public void SetSpecialChoosePet(int petId)
	{
		choosePetId = petId;
	}

	private void RecordJourneyStateChange(JourneyData journeyData, JourneyTaskState oldJourneyState, Dictionary<int, JourneyTargetState> oldJourneyTargetStates)
	{
		if (journeyData == null)
		{
			return;
		}
		if (journeyData.type == JourneyTaskType.Linear)
		{
			if (journeyData.sortTargetIds != null && journeyData.sortTargetIds.Count > 0)
			{
				int key = journeyData.sortTargetIds.get_Item(journeyData.sortTargetIds.Count - 1);
				if (oldJourneyTargetStates.TryGetValue(key, out var value) && journeyDataTargets.TryGetValue(key, out var value2) && value != JourneyTargetState.CANREWARD && value2.serverJourneyTargetState == JourneyTargetState.CANREWARD && !rewardingJourney.Contains(journeyData.journeyTaskId))
				{
					rewardingJourney.Add(journeyData.journeyTaskId);
				}
			}
			if (oldJourneyState != JourneyTaskState.GAINED && journeyData.state == JourneyTaskState.GAINED && !completedJourney.Contains(journeyData.journeyTaskId))
			{
				completedJourney.Add(journeyData.journeyTaskId);
			}
		}
		else if (journeyData.type == JourneyTaskType.Parallel)
		{
			if (oldJourneyState != JourneyTaskState.CANREWARD && journeyData.state == JourneyTaskState.CANREWARD && !rewardingJourney.Contains(journeyData.journeyTaskId))
			{
				rewardingJourney.Add(journeyData.journeyTaskId);
			}
			if (oldJourneyState != JourneyTaskState.GAINED && journeyData.state == JourneyTaskState.GAINED && !completedJourney.Contains(journeyData.journeyTaskId))
			{
				completedJourney.Add(journeyData.journeyTaskId);
			}
		}
	}

	public void RefreshJourney(SCJourneySync rspData)
	{
		bool flag = false;
		bool flag2 = taskWaitList.Contains(currentTraceJourneyTargetId);
		bool flag3 = false;
		rewardingJourney.Clear();
		completedJourney.Clear();
		Dictionary<int, JourneyTargetState> dictionary = new Dictionary<int, JourneyTargetState>();
		tempDirtyChapters.Clear();
		tempDirtyJourneys.Clear();
		tempDirtyUnlockJourney.Clear();
		VarList stateVar = VarList.Get();
		InitAllJourneyTask();
		stateVar.Clear();
		stateVar.AddInt(-1);
		if (rspData.ShouldSerializeProposalPage())
		{
			isRecommad = rspData.proposalPage;
		}
		int traceId = (int)rspData.traceId;
		List<JourneyGroup> journeyGroups = rspData.journeyGroups;
		List<JourneyTask> journeyTasks = rspData.journeyTasks;
		List<JourneyTarget> journeyTargets = rspData.journeyTargets;
		foreach (JourneyTarget item in journeyTargets)
		{
			int targetId = (int)item.targetId;
			if (journeyDataTargets.ContainsKey(targetId))
			{
				dictionary.set_Item(targetId, journeyDataTargets.get_Item(targetId).serverJourneyTargetState);
			}
		}
		foreach (JourneyGroup item2 in journeyGroups)
		{
			if (item2.groupIsUnlock && !unlockTabIds.Contains((int)item2.groupId))
			{
				unlockTabIds.Add((int)item2.groupId);
				tempDirtyUnlockJourney.Add((int)item2.groupId);
			}
		}
		foreach (JourneyTarget item3 in journeyTargets)
		{
			if (journeyDataTargets.ContainsKey((int)item3.targetId))
			{
				int journeyTargetProgressNum = (int)((item3.targetProgresses != null && item3.targetProgresses.Count > 0) ? item3.targetProgresses.get_Item(0).conditionVal : 0);
				JourneyTargetState targetRewardStatus = (JourneyTargetState)item3.targetRewardStatus;
				if (flag2 && item3.targetId == (uint)currentTraceJourneyTargetId && journeyDataTargets.get_Item((int)item3.targetId).serverJourneyTargetState == JourneyTargetState.PROGRESS && targetRewardStatus == JourneyTargetState.CANREWARD)
				{
					flag3 = true;
				}
				if (targetRewardStatus != journeyDataTargets.get_Item((int)item3.targetId).serverJourneyTargetState)
				{
					tempDirtyJourneys.Add(journeyDataTargets.get_Item((int)item3.targetId).journeyId);
				}
				journeyDataTargets.get_Item((int)item3.targetId).UpdateData(journeyTargetProgressNum, targetRewardStatus);
			}
			else
			{
				MJLog.LogError("journey_task_target中的id:{0} 前后端数据不一致，请检查一下", item3.targetId, ELogModule.Journey);
			}
		}
		foreach (JourneyTask item4 in journeyTasks)
		{
			if (journeyDatas.ContainsKey((int)item4.taskId))
			{
				int taskId = (int)item4.taskId;
				JourneyTaskState state = journeyDatas.get_Item(taskId).state;
				journeyDatas.get_Item(taskId).UpdateJourneyData(journeyDataTargets, (int)item4.taskRewardStatus, item4.taskIsUnlock);
				RecordJourneyStateChange(journeyDatas.get_Item(taskId), state, dictionary);
				TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(taskId);
				tempDirtyJourneys.Remove(taskId);
				tempDirtyChapters.Add(data.chapterTitle);
				if (item4.taskIsUnlock)
				{
					if (!uiTab2UnlockChapters.ContainsKey(data.tabId))
					{
						uiTab2UnlockChapters.Add(data.tabId, new List<int>());
					}
					if (!uiTab2UnlockChapters.get_Item(data.tabId).Contains(data.chapterTitle))
					{
						uiTab2UnlockChapters.get_Item(data.tabId).Add(data.chapterTitle);
					}
				}
			}
			else
			{
				MJLog.LogError("journey_task中的id:{0} 前后端数据不一致，请检查一下", item4.taskId, ELogModule.Journey);
			}
		}
		foreach (int tempDirtyJourney in tempDirtyJourneys)
		{
			TDJourneyTask data2 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(tempDirtyJourney);
			if (journeyDatas.ContainsKey(tempDirtyJourney))
			{
				JourneyTaskState state2 = journeyDatas.get_Item(tempDirtyJourney).state;
				journeyDatas.get_Item(tempDirtyJourney).UpdateJourneyData(journeyDataTargets, (int)journeyDatas.get_Item(tempDirtyJourney).state, journeyDatas.get_Item(tempDirtyJourney).isUnlock);
				RecordJourneyStateChange(journeyDatas.get_Item(tempDirtyJourney), state2, dictionary);
				tempDirtyChapters.Add(data2.chapterTitle);
			}
			else
			{
				MJLog.LogError("journey_task中的id:{0} 前后端数据不一致，请检查一下", tempDirtyJourney, ELogModule.Journey);
			}
		}
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyConditionData);
		if (flag3 && !AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward())
		{
			MarkTaskWaitDirty(currentTraceJourneyTargetId, rspData, traceId);
		}
		else
		{
			flag = RefreshTraceState(rspData, traceId, ref stateVar);
		}
		foreach (KeyValuePair<int, List<int>> item5 in chapters2Journey)
		{
			if (!tempDirtyChapters.Contains(item5.Key))
			{
				continue;
			}
			item5.Value.Sort((int journeyIdA, int journeyIdB) =>
			{
				JourneyTaskState state3 = journeyDatas.get_Item(journeyIdA).state;
				JourneyTaskState state4 = journeyDatas.get_Item(journeyIdB).state;
				int journeyTaskSortValue = GetJourneyTaskSortValue(state3);
				int journeyTaskSortValue2 = GetJourneyTaskSortValue(state4);
				if (journeyTaskSortValue != journeyTaskSortValue2)
				{
					return journeyTaskSortValue2.CompareTo(journeyTaskSortValue);
				}
				TDJourneyTask data3 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdA);
				TDJourneyTask data4 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdB);
				int num7 = data3.order.CompareTo(data4.order);
				return (num7 != 0) ? num7 : journeyIdA.CompareTo(journeyIdB);
			});
		}
		unnecessaryRecommandJourneyTaskId.Sort((int journeyIdA, int journeyIdB) =>
		{
			JourneyTaskState state3 = journeyDatas.get_Item(journeyIdA).state;
			JourneyTaskState state4 = journeyDatas.get_Item(journeyIdB).state;
			int journeyTaskSortValue = GetJourneyTaskSortValue(state3);
			int journeyTaskSortValue2 = GetJourneyTaskSortValue(state4);
			if (journeyTaskSortValue != journeyTaskSortValue2)
			{
				return journeyTaskSortValue2.CompareTo(journeyTaskSortValue);
			}
			TDJourneyTask data3 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdA);
			TDJourneyTask data4 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdB);
			int num7 = data3.order.CompareTo(data4.order);
			return (num7 != 0) ? num7 : journeyIdA.CompareTo(journeyIdB);
		});
		foreach (KeyValuePair<int, List<int>> uiTab2UnlockChapter in uiTab2UnlockChapters)
		{
			uiTab2UnlockChapter.Value.Sort((int chapterIdA, int chapterIdB) =>
			{
				TDJourneyChapter data3 = TDBaseTable<TDJourneyChapterTable, TDJourneyChapter, int>.GetData(chapterIdA);
				TDJourneyChapter data4 = TDBaseTable<TDJourneyChapterTable, TDJourneyChapter, int>.GetData(chapterIdB);
				int num7 = data3.sort.CompareTo(data4.sort);
				return (num7 != 0) ? num7 : chapterIdA.CompareTo(chapterIdB);
			});
		}
		foreach (int tempDirtyChapter in tempDirtyChapters)
		{
			if (!uiChapter2Journey.ContainsKey(tempDirtyChapter) || !chapters2Journey.TryGetValue(tempDirtyChapter, out var value))
			{
				continue;
			}
			List<JourneyItem> list = uiChapter2Journey.get_Item(tempDirtyChapter);
			list.Clear();
			for (int num = 0; num < value.Count; num++)
			{
				if (journeyDatas.TryGetValue(value.get_Item(num), out var value2) && value2.isUnlock)
				{
					UpdateJourneyItem(value2, list);
				}
			}
			RefreshJourneyReddotCorrespondingChapter(list);
		}
		UpdateRecommandJourneyItem();
		if (rspData.ShouldSerializeWindowShow())
		{
			isUnlockPageOpened = (int)rspData.windowShow;
		}
		if (rspData.ShouldSerializePointVal())
		{
			curPointVal = (int)rspData.pointVal;
			List<KeyValuePair<int, TDJourneyPointReward>> list2 = TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().ToList();
			if (hasCompleteBigReward != JourneyStarState.Complete)
			{
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					if (list2.get_Item(num2).Value.isBigReward == 1)
					{
						if (curPointVal >= list2.get_Item(num2).Value.point)
						{
							hasCompleteBigReward = JourneyStarState.Reward;
						}
						else
						{
							hasCompleteBigReward = JourneyStarState.Normal;
						}
					}
				}
			}
		}
		if (rspData.ShouldSerializeRewardIndex())
		{
			int rewardIndex = (int)rspData.rewardIndex;
			List<KeyValuePair<int, TDJourneyPointReward>> list3 = TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().ToList();
			pointRewarded.Clear();
			if (list3.Count > 32)
			{
				MJLog.LogError("journey_point_reward表中数据超过了32个 超出了服务器的存储范围 请联系策划和开发进行协商", ELogModule.Journey);
				return;
			}
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				int num4 = (rewardIndex >> num3) & 1;
				if (num4 == 1)
				{
					pointRewarded.Add(list3.get_Item(num3).Key);
				}
				if (list3.get_Item(num3).Value.isBigReward == 1)
				{
					if (num4 == 1)
					{
						hasCompleteBigReward = JourneyStarState.Complete;
					}
					else if (curPointVal >= list3.get_Item(num3).Value.point)
					{
						hasCompleteBigReward = JourneyStarState.Reward;
					}
					else
					{
						hasCompleteBigReward = JourneyStarState.Normal;
					}
				}
			}
		}
		if (rspData.specialItem != null)
		{
			finalGetSoulEssenceId = (int)rspData.specialItem.itemid;
		}
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyConditionData);
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyTaskServerData);
		VarList varList = VarList.Get();
		varList.AddInt(5001);
		EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.refreshEventTabs, varList);
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyTraceTask, stateVar);
		AzurWorld.RedDotMgr.MarkDirty(REWARDREDDOTSTR);
		AzurWorld.RedDotMgr.MarkDirty("JourneyTaskReward");
		AzurWorld.RedDotMgr.RefreshPendingNodes();
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "JourneyTask", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "JourneyTask_New", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "JourneyTaskReward", t2: true);
		if (flag)
		{
			VarList varList2 = VarList.Get();
			varList2.AddInt(5);
			EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.EndCurrTrace, varList2);
		}
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.RefreshScreenUI);
		VarList varList3 = VarList.Get();
		VarList varList4 = VarList.Get();
		varList3.AddInt(rewardingJourney.Count);
		for (int num5 = 0; num5 < rewardingJourney.Count; num5++)
		{
			varList3.AddInt(rewardingJourney.get_Item(num5));
		}
		varList4.AddInt(completedJourney.Count);
		for (int num6 = 0; num6 < completedJourney.Count; num6++)
		{
			varList4.AddInt(completedJourney.get_Item(num6));
		}
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyTaskRewarding, varList3);
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyTaskCompleted, varList4);
	}

	private bool RefreshTraceState(SCJourneySync rspData, int newCurrentTraceJourneyTargetId, ref VarList stateVar)
	{
		int num = (rspData.ShouldSerializeTraceId() ? newCurrentTraceJourneyTargetId : currentTraceJourneyTargetId);
		if (num > 0 && journeyDataTargets.TryGetValue(num, out var value) && value.serverJourneyTargetState == JourneyTargetState.COMPLETE)
		{
			if (rspData.ShouldSerializeTraceId())
			{
				m_ClientSetTraceReq = false;
			}
			if (currentTraceJourneyTargetId <= 0 && lastTraceTargetId == num)
			{
				return false;
			}
			lastTraceTargetId = num;
			stateVar.Clear();
			stateVar.AddInt(2);
			RefreshTraceJourney(currentTraceJourneyTargetId, 0);
			currentTraceJourneyTargetId = 0;
			return true;
		}
		bool result = false;
		JourneyDataTarget value4;
		if (rspData.ShouldSerializeTraceId())
		{
			if (newCurrentTraceJourneyTargetId != currentTraceJourneyTargetId)
			{
				if (newCurrentTraceJourneyTargetId > 0 && currentTraceJourneyTargetId <= 0)
				{
					bool clientSetTraceReq = m_ClientSetTraceReq;
					m_ClientSetTraceReq = false;
					if (!clientSetTraceReq && journeyDataTargets.TryGetValue(newCurrentTraceJourneyTargetId, out var value2) && IsJourneyTargetCompleteForTrace(value2))
					{
						lastTraceTargetId = newCurrentTraceJourneyTargetId;
						stateVar.Clear();
						stateVar.AddInt(2);
						result = true;
						newCurrentTraceJourneyTargetId = 0;
					}
					else
					{
						stateVar.Clear();
						stateVar.AddInt(1);
					}
				}
				else if (newCurrentTraceJourneyTargetId <= 0 && currentTraceJourneyTargetId > 0)
				{
					bool flag = journeyDataTargets.TryGetValue(currentTraceJourneyTargetId, out var value3) && value3.serverJourneyTargetState == JourneyTargetState.COMPLETE;
					bool clientCancelTraceReq = m_ClientCancelTraceReq;
					m_ClientCancelTraceReq = false;
					if (AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward())
					{
						if (flag)
						{
							lastTraceTargetId = currentTraceJourneyTargetId;
							stateVar.Clear();
							stateVar.AddInt(2);
							result = true;
						}
					}
					else if (flag && !clientCancelTraceReq)
					{
						lastTraceTargetId = currentTraceJourneyTargetId;
						stateVar.Clear();
						stateVar.AddInt(2);
						result = true;
					}
				}
				RefreshTraceJourney(currentTraceJourneyTargetId, newCurrentTraceJourneyTargetId);
				currentTraceJourneyTargetId = newCurrentTraceJourneyTargetId;
			}
		}
		else if (journeyDataTargets.TryGetValue(currentTraceJourneyTargetId, out value4) && value4.RefreshTraceState(currentTraceJourneyTargetId))
		{
			if (journeyDataTargets.ContainsKey(currentTraceJourneyTargetId) && (journeyDataTargets.get_Item(currentTraceJourneyTargetId).serverJourneyTargetState == JourneyTargetState.CANREWARD || journeyDataTargets.get_Item(currentTraceJourneyTargetId).serverJourneyTargetState == JourneyTargetState.COMPLETE))
			{
				lastTraceTargetId = currentTraceJourneyTargetId;
			}
			stateVar.Clear();
			stateVar.AddInt(2);
			result = true;
			if (target2Journey.TryGetValue(currentTraceJourneyTargetId, out var value5))
			{
				if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(value5))
				{
					int chapterTitle = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(value5).chapterTitle;
					tempDirtyChapters.Add(chapterTitle);
				}
				else
				{
					MJLog.LogError("id:{0} 不存在于journey_task表中，请检查一下", value5, ELogModule.Journey);
				}
			}
			else
			{
				MJLog.LogError("旧追踪旅途的id:{0} target2Journey结构里没有，请开发和服务器检查一下", currentTraceJourneyTargetId, ELogModule.Journey);
			}
			currentTraceJourneyTargetId = newCurrentTraceJourneyTargetId;
		}
		return result;
	}

	private void MarkTaskWaitDirty(int journeyTargetId, SCJourneySync rspData, int newCurrentTraceJourneyTargetId)
	{
		int num = taskWaitList.IndexOf(journeyTargetId);
		if (num >= 0 && num < taskWaitChecks.Count)
		{
			taskWaitChecks.get_Item(num).dirtyWait = true;
			taskWaitRspData = rspData;
			taskWaitNewCurrentTraceJourneyTargetId = newCurrentTraceJourneyTargetId;
		}
	}

	private void UpdateRecommandJourneyItem()
	{
		newPlayerNecessaryJourneyTasks.Clear();
		newPlayerUnNecssaryJourneyTasks.Clear();
		BuildRecommandJourneyItems(unnecessaryRecommandJourneyTaskId, newPlayerNecessaryJourneyTasks, newPlayerUnNecssaryJourneyTasks);
	}

	private void BuildRecommandJourneyItems(List<int> sortedUnnecessaryJourneyIds, List<JourneyItem> necessaryJourneyItems, List<JourneyItem> unNecessaryJourneyItems)
	{
		if (!isRecommad)
		{
			return;
		}
		foreach (int sortedUnnecessaryJourneyId in sortedUnnecessaryJourneyIds)
		{
			if (journeyDatas.TryGetValue(sortedUnnecessaryJourneyId, out var value) && value.isUnlock)
			{
				UpdateJourneyItem(value, unNecessaryJourneyItems);
			}
		}
		if (!journeyDatas.ContainsKey(firstNecessaryJourneyId))
		{
			return;
		}
		necessaryIdLoopErrorCheck.Clear();
		JourneyData journeyData = journeyDatas.get_Item(firstNecessaryJourneyId);
		if (!journeyData.isUnlock)
		{
			MJLog.LogError("第一个必修任务id:{0}没有解锁 好像不太对 请策划 开发检查一下配置和逻辑", journeyData.journeyTaskId, ELogModule.Journey);
		}
		while (journeyData.isUnlock)
		{
			if (!necessaryIdLoopErrorCheck.Contains(journeyData.journeyTaskId))
			{
				necessaryIdLoopErrorCheck.Add(journeyData.journeyTaskId);
				if (!IsJourneyTaskAllTargetCompleted(journeyData.journeyTaskId))
				{
					break;
				}
				TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyData.journeyTaskId);
				if (!TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(data.nextTask))
				{
					break;
				}
				if (journeyDatas.ContainsKey(data.nextTask))
				{
					if (!journeyDatas.get_Item(data.nextTask).isUnlock)
					{
						break;
					}
					journeyData = journeyDatas.get_Item(data.nextTask);
					continue;
				}
				MJLog.LogError("id:{0} 不存在于journey_task表中，请检查一下journey_task表中的id:{1}对应的nextTask", data.id, data.nextTask, ELogModule.Journey);
				break;
			}
			MJLog.LogError("旅途的必修任务的解锁关系配成循环结构了！！！！，journey_task的id:{0} 请策划检查一下", ELogModule.Journey);
			break;
		}
		if (journeyData.isUnlock)
		{
			UpdateJourneyItem(journeyData, necessaryJourneyItems);
		}
	}

	private void UpdateJourneyItem(JourneyData journeyData, List<JourneyItem> journeyItems)
	{
		if (journeyData.sortTargetIds.Count == 0)
		{
			return;
		}
		if (journeyData.type == JourneyTaskType.Parallel)
		{
			JourneyItem item = default;
			item.Init(journeyData.journeyTaskId, -1, JourneyItemType.Task, JourneyTaskType.Parallel);
			journeyItems.Add(item);
			for (int i = 0; i < journeyData.sortTargetIds.Count; i++)
			{
				JourneyItem item2 = default;
				item2.Init(journeyData.journeyTaskId, journeyData.sortTargetIds.get_Item(i), JourneyItemType.Target, JourneyTaskType.Parallel);
				journeyItems.Add(item2);
			}
		}
		else if (journeyData.type == JourneyTaskType.Linear)
		{
			JourneyItem item3 = default;
			item3.Init(journeyData.journeyTaskId, -1, JourneyItemType.Task, JourneyTaskType.Linear);
			journeyItems.Add(item3);
		}
	}

	private void RefreshTraceJourney(int curTargetId, int newTargetId)
	{
		if (journeyDataTargets.TryGetValue(curTargetId, out var value))
		{
			value.RefreshTraceState(newTargetId);
			if (target2Journey.TryGetValue(curTargetId, out var value2))
			{
				if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(value2))
				{
					int chapterTitle = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(value2).chapterTitle;
					tempDirtyChapters.Add(chapterTitle);
				}
				else
				{
					MJLog.LogError("id:{0} 不存在于journey_task表中，请检查一下", value2, ELogModule.Journey);
				}
			}
			else
			{
				MJLog.LogError("旧追踪旅途的id:{0} target2Journey结构里没有，请开发和服务器检查一下", curTargetId, ELogModule.Journey);
			}
		}
		if (!journeyDataTargets.TryGetValue(newTargetId, out var value3))
		{
			return;
		}
		value3.RefreshTraceState(newTargetId);
		if (target2Journey.TryGetValue(newTargetId, out var value4))
		{
			if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(value4))
			{
				int chapterTitle2 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(value4).chapterTitle;
				tempDirtyChapters.Add(chapterTitle2);
			}
			else
			{
				MJLog.LogError("id:{0} 不存在于journey_task表中，请检查一下", value4, ELogModule.Journey);
			}
		}
		else
		{
			MJLog.LogError("下发的追踪旅途的id:{0} target2Journey结构里没有，请开发和服务器检查一下", newTargetId, ELogModule.Journey);
		}
	}

	private bool IsCorrespondingJourneyItemComplete(List<JourneyItem> journeyItems, out int completedNum)
	{
		completedNum = 0;
		foreach (JourneyItem journeyItem in journeyItems)
		{
			if (journeyItem.taskType == JourneyTaskType.Parallel)
			{
				if (journeyItem.type == JourneyItemType.Target)
				{
					if (GetJourneyTaskServerTargetState(journeyItem.targetId) == JourneyTargetState.COMPLETE)
					{
						completedNum++;
					}
				}
				else if (journeyItem.type == JourneyItemType.Task && GetJourneyTaskState(journeyItem.journeyId) == JourneyTaskState.GAINED)
				{
					completedNum++;
				}
			}
			else if (journeyItem.taskType == JourneyTaskType.Linear && GetJourneyTaskState(journeyItem.journeyId) == JourneyTaskState.GAINED)
			{
				completedNum++;
			}
		}
		return completedNum == journeyItems.Count;
	}

	public bool IsOpenedUnlockPage()
	{
		return isUnlockPageOpened == 1;
	}

	public bool IsRecommad()
	{
		return isRecommad;
	}

	public void SetOpenedUnlockPage()
	{
		isUnlockPageOpened = 1;
	}

	public void TryToOpenUnlockWindow()
	{
	}

	public JourneyData GetJoureyDataByJourneyId(int journeyTaskId)
	{
		if (journeyDatas.ContainsKey(journeyTaskId))
		{
			return journeyDatas.get_Item(journeyTaskId);
		}
		MJLog.LogError("旅途Id {0} 没有在缓存数据中，请检查逻辑", journeyTaskId, ELogModule.Journey);
		return null;
	}

	public JourneyDataTarget GetJourneyTargetTask(int targetId)
	{
		if (!journeyDataTargets.ContainsKey(targetId))
		{
			return null;
		}
		return journeyDataTargets.get_Item(targetId);
	}

	public JourneyTaskState GetJourneyTaskState(int journeyTaskId)
	{
		if (journeyDatas.ContainsKey(journeyTaskId))
		{
			return journeyDatas.get_Item(journeyTaskId).state;
		}
		MJLog.LogError("本地旅途的缓存数据中缺少 journeyTaskId {0} 请检查一下逻辑", journeyTaskId, ELogModule.Journey);
		return JourneyTaskState.EXECUTING;
	}

	public JourneyTargetState GetJourneyTaskServerTargetState(int journeyTaskTargetId)
	{
		if (journeyDataTargets.ContainsKey(journeyTaskTargetId))
		{
			return journeyDataTargets.get_Item(journeyTaskTargetId).serverJourneyTargetState;
		}
		MJLog.LogError("本地旅途的缓存数据中缺少 journeyTargetId {0} 请检查一下逻辑", journeyTaskTargetId, ELogModule.Journey);
		return JourneyTargetState.PROGRESS;
	}

	public JourneyTargetState GetJourneyTaskTargetState(int journeyTaskTargetId)
	{
		if (journeyDataTargets.ContainsKey(journeyTaskTargetId))
		{
			return journeyDataTargets.get_Item(journeyTaskTargetId).serverJourneyTargetState;
		}
		MJLog.LogError("本地旅途的缓存数据中缺少 journeyTargetId {0} 请检查一下逻辑", journeyTaskTargetId, ELogModule.Journey);
		return JourneyTargetState.PROGRESS;
	}

	public bool IsJourneyTaskAllTargetCompleted(int journeyTaskId)
	{
		if (journeyDatas.ContainsKey(journeyTaskId))
		{
			List<int> sortTargetIds = journeyDatas.get_Item(journeyTaskId).sortTargetIds;
			if (sortTargetIds.Count == 0)
			{
				return false;
			}
			int num = 0;
			foreach (int item in sortTargetIds)
			{
				if (journeyDataTargets.TryGetValue(item, out var value) && value.serverJourneyTargetState == JourneyTargetState.COMPLETE)
				{
					num++;
				}
			}
			return num == sortTargetIds.Count;
		}
		MJLog.LogError("id:{0} 在jounreyDatas缓存结构中不存在 请检查一下", journeyTaskId, ELogModule.Journey);
		return false;
	}

	public bool IsHasCanRewardInChapter(int chapter)
	{
		if (uiChapter2Journey.TryGetValue(chapter, out var value))
		{
			foreach (JourneyItem item in value)
			{
				if (item.taskType == JourneyTaskType.Parallel)
				{
					if (item.type == JourneyItemType.Target)
					{
						if (GetJourneyTaskServerTargetState(item.targetId) == JourneyTargetState.CANREWARD)
						{
							return true;
						}
					}
					else if (item.type == JourneyItemType.Task && GetJourneyTaskState(item.journeyId) == JourneyTaskState.CANREWARD)
					{
						return true;
					}
				}
				else if (item.taskType == JourneyTaskType.Linear && GetJourneyTaskState(item.journeyId) == JourneyTaskState.CANREWARD)
				{
					return true;
				}
			}
			return false;
		}
		MJLog.LogError("chapter:{0} 不存在于uiChapter2Journey这个结构中，请检查一下逻辑", ELogModule.Journey);
		return false;
	}

	public bool IsUnlockJourneyCompletedAll(int tabId, out bool isAllJourneyCompleted)
	{
		List<int> allChapterByTabId = GetAllChapterByTabId(tabId);
		isAllJourneyCompleted = false;
		if (allChapterByTabId == null)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in allChapterByTabId)
		{
			List<JourneyItem> journeyByChapterId = GetJourneyByChapterId(item);
			int count = journeyByChapterId.Count;
			int num3 = 0;
			if (chapters2JourneyItemCount.ContainsKey(item))
			{
				num3 = chapters2JourneyItemCount.get_Item(item);
			}
			else
			{
				MJLog.LogError("chapterId:{0} 不存在于缓存数据中，请检查逻辑", item, ELogModule.Journey);
			}
			IsCorrespondingJourneyItemComplete(journeyByChapterId, out var completedNum);
			bool flag = false;
			if (chapters2Journey.TryGetValue(item, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (journeyDatas.TryGetValue(value.get_Item(i), out var value2) && value2.isUnlock && value2.sortTargetIds.Count == 0)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				if (num3 == completedNum)
				{
					num2++;
				}
				if (completedNum == count)
				{
					num++;
				}
			}
		}
		isAllJourneyCompleted = num2 == allChapterByTabId.Count;
		return num == allChapterByTabId.Count;
	}

	public bool RecommandIsCompleteAll(out bool isAllJourneyCompleted)
	{
		isAllJourneyCompleted = true;
		foreach (KeyValuePair<int, JourneyData> recommadjourneyData in recommadjourneyDatas)
		{
			JourneyData value = recommadjourneyData.Value;
			if (value.state != JourneyTaskState.GAINED)
			{
				isAllJourneyCompleted = false;
				break;
			}
			if (value.type != JourneyTaskType.Parallel)
			{
				continue;
			}
			foreach (int sortTargetId in value.sortTargetIds)
			{
				if (journeyDataTargets.ContainsKey(sortTargetId))
				{
					if (journeyDataTargets.get_Item(sortTargetId).serverJourneyTargetState != JourneyTargetState.COMPLETE)
					{
						isAllJourneyCompleted = false;
						break;
					}
					continue;
				}
				MJLog.LogError("targetId:{0} 不在journeyDataTargets缓存中 请检查一下", sortTargetId, ELogModule.Journey);
				isAllJourneyCompleted = false;
				break;
			}
		}
		int completedNum2;
		if (IsCorrespondingJourneyItemComplete(newPlayerNecessaryJourneyTasks, out var _))
		{
			return IsCorrespondingJourneyItemComplete(newPlayerUnNecssaryJourneyTasks, out completedNum2);
		}
		return false;
	}

	public bool isJourneyUnlock(int journeyTaskId)
	{
		if (journeyDatas.ContainsKey(journeyTaskId))
		{
			return journeyDatas.get_Item(journeyTaskId).isUnlock;
		}
		MJLog.LogError("本地旅途的缓存数据中缺少 journeyTaskId {0} 请检查一下逻辑", journeyTaskId, ELogModule.Journey);
		return false;
	}

	public bool CanSetJourneyTrace(int journeyTargetId)
	{
		if (journeyTargetId <= 0 || !TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(journeyTargetId) || !journeyDataTargets.TryGetValue(journeyTargetId, out var value) || value == null || !journeyDatas.TryGetValue(value.journeyId, out var value2) || value2 == null || !value2.isUnlock)
		{
			return false;
		}
		if (value.serverJourneyTargetState != JourneyTargetState.PROGRESS)
		{
			return value.serverJourneyTargetState == JourneyTargetState.CANREWARD;
		}
		return true;
	}

	public bool isJourneyTargetUnlock(int journeyTargetId)
	{
		if (target2Journey.ContainsKey(journeyTargetId))
		{
			int num = target2Journey.get_Item(journeyTargetId);
			if (journeyDatas.ContainsKey(num))
			{
				return journeyDatas.get_Item(num).isUnlock;
			}
			MJLog.LogError("本地旅途的缓存数据中缺少 journeyTaskId {0} 请检查一下逻辑", num, ELogModule.Journey);
			return false;
		}
		MJLog.LogError("本地旅途的缓存数据中缺少 journeyTargetId {0} 请检查一下逻辑", journeyTargetId, ELogModule.Journey);
		return false;
	}

	public bool IsJourneyTabUnlock(int tab)
	{
		return unlockTabIds.Contains(tab);
	}

	public List<JourneyItem> GetNecessaryJourney()
	{
		return newPlayerNecessaryJourneyTasks;
	}

	public List<JourneyItem> GetUnNecessaryJourney()
	{
		return newPlayerUnNecssaryJourneyTasks;
	}

	public List<JourneyItem> GetJourneyByChapterId(int chapterId)
	{
		if (uiChapter2Journey.TryGetValue(chapterId, out var value))
		{
			return value;
		}
		MJLog.LogError("chapterId:{0} 在结构中不存在 请检查数据传递是否有误", chapterId, ELogModule.Journey);
		return null;
	}

	public List<int> GetAllChapterByTabId(int tabId)
	{
		if (uiTab2UnlockChapters.TryGetValue(tabId, out var value))
		{
			return value;
		}
		MJLog.LogError("tabId:{0} 在结构uiTab2UnlockChapters中不存在 请检查数据传递是否有误", tabId, ELogModule.Journey);
		return null;
	}

	public List<int> GetAllUnLockChapterByTabId(int tabId)
	{
		if (uiTab2UnlockChapters.TryGetValue(tabId, out var value))
		{
			return value;
		}
		MJLog.LogError("tabId:{0} 在journey_tab表中不存在 chapters数据请策划检查一下表配置", tabId, ELogModule.Journey);
		return null;
	}

	public List<int> GetTabIds()
	{
		return tabIds;
	}

	public List<int> GetUnTabIds()
	{
		return unlockTabIds;
	}

	public int GetTabByChapter(int chapter)
	{
		if (chapter2Tab.ContainsKey(chapter))
		{
			return chapter2Tab.get_Item(chapter);
		}
		MJLog.LogError("chapter:{0} 在缓存chapter2Tab中不存在 请检查一下逻辑流程", chapter, ELogModule.Journey);
		return -1;
	}

	public int GetJourneyIdByTargetId(int targetId)
	{
		if (!target2Journey.ContainsKey(targetId))
		{
			return -1;
		}
		return target2Journey.get_Item(targetId);
	}

	public JourneyStarState HasBigReward()
	{
		return hasCompleteBigReward;
	}

	public List<int> GetAllPointRewarded()
	{
		return pointRewarded;
	}

	public int GetCurPointReward()
	{
		return curPointVal;
	}

	public int GetMaxPointReward()
	{
		return maxPointVal;
	}

	public int GetBigRewardItemId()
	{
		return bigRewardItem;
	}

	public int GetFinalSoulEssenceId()
	{
		return finalGetSoulEssenceId;
	}

	public bool HasBottomReward()
	{
		int curPointReward = StoreManager.GetStore<JourneyStore>().GetCurPointReward();
		foreach (KeyValuePair<int, TDJourneyPointReward> item in TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance())
		{
			if (!StoreManager.GetStore<JourneyStore>().GetAllPointRewarded().Contains(item.Key) && curPointReward >= item.Value.point)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllJourneyCompleted()
	{
		if (hasCompleteBigReward != JourneyStarState.Complete)
		{
			return false;
		}
		int count = journeyDatas.Count;
		int num = 0;
		foreach (KeyValuePair<int, JourneyData> journeyData in journeyDatas)
		{
			if (journeyData.Value.state == JourneyTaskState.GAINED)
			{
				num++;
			}
		}
		return num == count;
	}

	public bool IsLastNecessaryComplete(out int nextTaskId)
	{
		nextTaskId = -1;
		necessaryIdLoopErrorCheck.Clear();
		JourneyData journeyData = journeyDatas.get_Item(firstNecessaryJourneyId);
		if (!journeyData.isUnlock)
		{
			MJLog.LogError("第一个必修任务id:{0}没有解锁 好像不太对 请策划 开发检查一下配置和逻辑", journeyData.journeyTaskId, ELogModule.Journey);
		}
		while (journeyData.isUnlock)
		{
			if (!necessaryIdLoopErrorCheck.Contains(journeyData.journeyTaskId))
			{
				necessaryIdLoopErrorCheck.Add(journeyData.journeyTaskId);
				if (!IsJourneyTaskAllTargetCompleted(journeyData.journeyTaskId))
				{
					return false;
				}
				TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyData.journeyTaskId);
				if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(data.nextTask))
				{
					if (journeyDatas.ContainsKey(data.nextTask))
					{
						if (journeyDatas.get_Item(data.nextTask).isUnlock)
						{
							journeyData = journeyDatas.get_Item(data.nextTask);
							continue;
						}
						nextTaskId = data.nextTask;
						return true;
					}
					MJLog.LogError("id:{0} 不存在于journey_task表中，请检查一下journey_task表中的id:{1}对应的nextTask", data.id, data.nextTask, ELogModule.Journey);
					break;
				}
				return true;
			}
			MJLog.LogError("旅途的必修任务的解锁关系配成循环结构了！！！！，journey_task的id:{0} 请策划检查一下", ELogModule.Journey);
			break;
		}
		return false;
	}

	public int GetCurrentTraceTargetId()
	{
		return currentTraceJourneyTargetId;
	}

	public int GetLastTraceTargetId()
	{
		return lastTraceTargetId;
	}

	public void UpdateCurrentShowTraceTargetId(int targetId)
	{
		currentShowTraceJourneyTargetId = targetId;
	}

	public JourneyDataTarget GetCurrentShowTraceInfo(out bool isLimit, out string limitTxt, out string traceSceneTxt, out bool isCurrentScene)
	{
		isLimit = false;
		limitTxt = string.Empty;
		traceSceneTxt = string.Empty;
		isCurrentScene = false;
		if (journeyDataTargets.TryGetValue(currentTraceJourneyTargetId, out var value))
		{
			AzurWorld.JourneyMgr.TryGetTraceInfo(currentTraceJourneyTargetId, out var traceInfo);
			if (traceInfo != null)
			{
				isLimit = !traceInfo.canTrace;
				limitTxt = traceInfo.blockDesc;
				traceSceneTxt = traceInfo.traceSceneText;
				isCurrentScene = traceInfo.isCurrentScene;
			}
			return value;
		}
		return null;
	}

	public RewardData GetQiboSelectedResult(int id, int num, out bool hasQibo, out string texPath)
	{
		RewardData result = default;
		if (choosePetId > 0 && QiboSelected.ContainsKey(choosePetId))
		{
			result.itemType = 3;
			result.itemId = QiboSelected.get_Item(choosePetId);
			result.itemNum = num;
			hasQibo = true;
			texPath = GetQiBoBg(choosePetId);
		}
		else
		{
			result.itemType = 3;
			result.itemId = id;
			result.itemNum = 1;
			hasQibo = false;
			texPath = string.Empty;
		}
		return result;
	}

	public bool BigRewardCompleted()
	{
		return hasCompleteBigReward == JourneyStarState.Complete;
	}

	private string GetQiBoBg(int itemId)
	{
		tempQiboLevel.Clear();
		int num = 0;
		int num2 = 100;
		while (itemId > 0 && num < num2)
		{
			num++;
			if (!TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(itemId) && TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetInstance().HasKey(itemId))
			{
				itemId = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(itemId).petId;
			}
			tempQiboLevel.Add(itemId);
			itemId = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(itemId).nextPetId;
		}
		Dictionary<ulong, PetData> ownPetDic = StoreManager.GetStore<PetStore>().GetOwnPetDic();
		int num3 = 0;
		foreach (KeyValuePair<ulong, PetData> item in ownPetDic)
		{
			if (tempQiboLevel.Contains(item.Value.configId))
			{
				int num4 = tempQiboLevel.IndexOf(item.Value.configId);
				if (num3 < num4)
				{
					num3 = num4;
				}
			}
		}
		if (tempQiboLevel.Count > 0)
		{
			int key = tempQiboLevel.get_Item(num3);
			if (!qiBoPaths.ContainsKey(key))
			{
				return string.Empty;
			}
			return qiBoPaths.get_Item(key);
		}
		return string.Empty;
	}

	public int GetPrioityJourneyTargetTask()
	{
		int key = lastTraceTargetId;
		if (journeyDataTargets.TryGetValue(key, out var value) && journeyDatas.TryGetValue(value.journeyId, out var value2) && value2 != null && value2.isUnlock && !IsJourneyDataCompleteForTrace(value2))
		{
			int firstUnfinishedJourneyTargetId = GetFirstUnfinishedJourneyTargetId(value2);
			if (firstUnfinishedJourneyTargetId > 0)
			{
				return firstUnfinishedJourneyTargetId;
			}
		}
		int firstUnfinishedJourneyTargetIdByPriority = GetFirstUnfinishedJourneyTargetIdByPriority((JourneyData journeyData) => journeyData.isNecessary);
		if (firstUnfinishedJourneyTargetIdByPriority > 0)
		{
			return firstUnfinishedJourneyTargetIdByPriority;
		}
		int firstUnfinishedJourneyTargetIdByPriority2 = GetFirstUnfinishedJourneyTargetIdByPriority((JourneyData journeyData) => journeyData.isRecommand);
		if (firstUnfinishedJourneyTargetIdByPriority2 > 0)
		{
			return firstUnfinishedJourneyTargetIdByPriority2;
		}
		int firstUnfinishedJourneyTargetIdByPriority3 = GetFirstUnfinishedJourneyTargetIdByPriority((JourneyData journeyData) => true);
		if (firstUnfinishedJourneyTargetIdByPriority3 > 0)
		{
			return firstUnfinishedJourneyTargetIdByPriority3;
		}
		return -1;
	}

	private int GetFirstUnfinishedJourneyTargetIdByPriority(Func<JourneyData, bool> predicate)
	{
		List<JourneyData> list = new List<JourneyData>();
		foreach (KeyValuePair<int, JourneyData> journeyData in journeyDatas)
		{
			JourneyData value = journeyData.Value;
			if (value != null && value.isUnlock && !IsJourneyDataCompleteForTrace(value) && predicate(value))
			{
				list.Add(value);
			}
		}
		list.Sort((JourneyData journeyDataA, JourneyData journeyDataB) => journeyDataA.journeyTaskId.CompareTo(journeyDataB.journeyTaskId));
		for (int num = 0; num < list.Count; num++)
		{
			int firstUnfinishedJourneyTargetId = GetFirstUnfinishedJourneyTargetId(list.get_Item(num));
			if (firstUnfinishedJourneyTargetId > 0)
			{
				return firstUnfinishedJourneyTargetId;
			}
		}
		return -1;
	}

	private int GetFirstUnfinishedJourneyTargetId(JourneyData journeyData)
	{
		if (journeyData == null || journeyData.sortTargetIds == null)
		{
			return -1;
		}
		for (int i = 0; i < journeyData.sortTargetIds.Count; i++)
		{
			int num = journeyData.sortTargetIds.get_Item(i);
			if (!journeyDataTargets.TryGetValue(num, out var value))
			{
				MJLog.LogError("targetId:{0} 不在journeyDataTargets缓存中 请检查一下", num, ELogModule.Journey);
			}
			else if (CanSetJourneyTrace(num) && !IsJourneyTargetCompleteForTrace(value))
			{
				return num;
			}
		}
		return -1;
	}

	private bool IsJourneyTargetCompleteForTrace(JourneyDataTarget journeyTarget)
	{
		if (!AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward())
		{
			if (journeyTarget != null)
			{
				if (journeyTarget.serverJourneyTargetState != JourneyTargetState.CANREWARD)
				{
					return journeyTarget.serverJourneyTargetState == JourneyTargetState.COMPLETE;
				}
				return true;
			}
			return false;
		}
		if (journeyTarget != null)
		{
			return journeyTarget.serverJourneyTargetState == JourneyTargetState.COMPLETE;
		}
		return false;
	}

	private bool IsJourneyDataCompleteForTrace(JourneyData journeyData)
	{
		if (!AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward())
		{
			if (journeyData != null)
			{
				if (journeyData.state != JourneyTaskState.CANREWARD)
				{
					return journeyData.state == JourneyTaskState.GAINED;
				}
				return true;
			}
			return false;
		}
		if (journeyData != null)
		{
			return journeyData.state == JourneyTaskState.GAINED;
		}
		return false;
	}

	private int GetJourneyTaskSortValue(JourneyTaskState state)
	{
		return state switch
		{
			JourneyTaskState.CANREWARD => 3, 
			JourneyTaskState.EXECUTING => 2, 
			JourneyTaskState.GAINED => 1, 
			_ => 0, 
		};
	}

	public List<JourneyItem> PredictClaimJourneyItems(int chapterId, List<int> journeyIds)
	{
		if (journeyIds == null || journeyIds.Count == 0)
		{
			return null;
		}
		if (!chapters2Journey.TryGetValue(chapterId, out var value))
		{
			return null;
		}
		List<ClaimPredictionBackup> backups = BeginClaimPrediction(journeyIds);
		try
		{
			List<int> list = new List<int>(value);
			SortJourneyIdsByState(list);
			List<JourneyItem> list2 = new List<JourneyItem>();
			for (int i = 0; i < list.Count; i++)
			{
				if (journeyDatas.TryGetValue(list.get_Item(i), out var value2) && value2.isUnlock)
				{
					UpdateJourneyItem(value2, list2);
				}
			}
			return list2;
		}
		finally
		{
			EndClaimPrediction(backups);
		}
	}

	public void PredictClaimRecommandJourneyItems(List<int> journeyIds, out List<JourneyItem> necessaryItems, out List<JourneyItem> unNecessaryItems)
	{
		necessaryItems = null;
		unNecessaryItems = null;
		if (!isRecommad || journeyIds == null || journeyIds.Count == 0)
		{
			return;
		}
		List<ClaimPredictionBackup> backups = BeginClaimPrediction(journeyIds);
		try
		{
			List<int> list = new List<int>(unnecessaryRecommandJourneyTaskId);
			SortJourneyIdsByState(list);
			necessaryItems = new List<JourneyItem>();
			unNecessaryItems = new List<JourneyItem>();
			BuildRecommandJourneyItems(list, necessaryItems, unNecessaryItems);
		}
		finally
		{
			EndClaimPrediction(backups);
		}
	}

	private List<ClaimPredictionBackup> BeginClaimPrediction(List<int> journeyIds)
	{
		List<ClaimPredictionBackup> list = new List<ClaimPredictionBackup>();
		for (int i = 0; i < journeyIds.Count; i++)
		{
			int num = journeyIds.get_Item(i);
			if (!journeyDatas.TryGetValue(num, out var value))
			{
				continue;
			}
			ClaimPredictionBackup claimPredictionBackup = new ClaimPredictionBackup();
			claimPredictionBackup.journeyId = num;
			claimPredictionBackup.journeyState = value.state;
			for (int j = 0; j < value.sortTargetIds.Count; j++)
			{
				int num2 = value.sortTargetIds.get_Item(j);
				if (journeyDataTargets.TryGetValue(num2, out var value2) && value2.serverJourneyTargetState == JourneyTargetState.CANREWARD)
				{
					claimPredictionBackup.claimedTargetIds.Add(num2);
					value2.UpdateData(value2.journeyTargetProgressNum, JourneyTargetState.COMPLETE);
				}
			}
			if (claimPredictionBackup.claimedTargetIds.Count <= 0 && value.state != JourneyTaskState.CANREWARD)
			{
				continue;
			}
			int status = (int)value.state;
			if (value.type == JourneyTaskType.Parallel)
			{
				int num3 = 0;
				for (int k = 0; k < value.sortTargetIds.Count; k++)
				{
					if (journeyDataTargets.TryGetValue(value.sortTargetIds.get_Item(k), out var value3) && value3.serverJourneyTargetState == JourneyTargetState.COMPLETE)
					{
						num3++;
					}
				}
				status = ((num3 >= value.needCompleteNum) ? 2 : 0);
			}
			value.UpdateJourneyData(journeyDataTargets, status, value.isUnlock);
			list.Add(claimPredictionBackup);
		}
		return list;
	}

	private void EndClaimPrediction(List<ClaimPredictionBackup> backups)
	{
		for (int i = 0; i < backups.Count; i++)
		{
			ClaimPredictionBackup claimPredictionBackup = backups.get_Item(i);
			for (int j = 0; j < claimPredictionBackup.claimedTargetIds.Count; j++)
			{
				if (journeyDataTargets.TryGetValue(claimPredictionBackup.claimedTargetIds.get_Item(j), out var value))
				{
					value.UpdateData(value.journeyTargetProgressNum, JourneyTargetState.CANREWARD);
				}
			}
			if (journeyDatas.TryGetValue(claimPredictionBackup.journeyId, out var value2))
			{
				value2.UpdateJourneyData(journeyDataTargets, (int)claimPredictionBackup.journeyState, value2.isUnlock);
			}
		}
	}

	private void SortJourneyIdsByState(List<int> journeyIds)
	{
		journeyIds.Sort((int journeyIdA, int journeyIdB) =>
		{
			JourneyTaskState state = journeyDatas.get_Item(journeyIdA).state;
			JourneyTaskState state2 = journeyDatas.get_Item(journeyIdB).state;
			int journeyTaskSortValue = GetJourneyTaskSortValue(state);
			int journeyTaskSortValue2 = GetJourneyTaskSortValue(state2);
			if (journeyTaskSortValue != journeyTaskSortValue2)
			{
				return journeyTaskSortValue2.CompareTo(journeyTaskSortValue);
			}
			TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdA);
			TDJourneyTask data2 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdB);
			int num = data.order.CompareTo(data2.order);
			return (num != 0) ? num : journeyIdA.CompareTo(journeyIdB);
		});
	}

	public override void Initialize()
	{
		if (!_init)
		{
			_init = true;
			m_journeyTaskSortComparer = new JourneyTaskSortComparer(this);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.UpdateModuleTaskServerData, OnTaskWaitModuleTaskServerData);
			AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyRewardServerData, OnEventJourneyRewardServerDataSync);
			EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.SystemUnlockGuideEvent, OnSystemUnlock);
			EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.InitSystem, OnSystemUnlockInit);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		}
	}

	public override void Clear()
	{
		if (_init)
		{
			_init = false;
		}
		bRedDotsInited = false;
		firstNecessaryJourneyId = -1;
		choosePetId = -1;
		completeJourneyTaskIds.Clear();
		tabIds.Clear();
		uiTab2UnlockChapters.Clear();
		uiChapter2Journey.Clear();
		chapter2Tab.Clear();
		target2Journey.Clear();
		chapters2JourneyItemCount.Clear();
		pointRewarded.Clear();
		recommadjourneyDatas.Clear();
		chapters2Journey.Clear();
		unnecessaryRecommandJourneyTaskId.Clear();
		QiboSelected.Clear();
		taskWaitList.Clear();
		taskWaitChecks.Clear();
		unlockTabIds.Clear();
		necessaryIdLoopErrorCheck.Clear();
		journeyDatas.Clear();
		journeyDataTargets.Clear();
		taskWaitRspData = null;
		taskWaitNewCurrentTraceJourneyTargetId = -1;
		m_ClientCancelTraceReq = false;
		m_ClientSetTraceReq = false;
		_currentTraceJourneyTargetId = -1;
		_currentTraceJourneyTarget = default;
		isLimit = false;
		currentShowTraceJourneyTargetId = -1;
		lastTraceTargetId = -1;
		ClearAllReddotCache();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.UpdateModuleTaskServerData, OnTaskWaitModuleTaskServerData);
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyRewardServerData, OnEventJourneyRewardServerDataSync);
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.SystemUnlockGuideEvent, OnSystemUnlock);
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.InitSystem, OnSystemUnlockInit);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
	}

	public void InitAllJourneyTask()
	{
		if (uiChapter2Journey == null || uiChapter2Journey.Count <= 0 || journeyDatas == null || journeyDatas.Count <= 0 || journeyDataTargets == null || journeyDataTargets.Count <= 0 || !bRedDotsInited)
		{
			completeJourneyTaskIds.Clear();
			QiboSelected.Clear();
			tabIds.Clear();
			uiTab2UnlockChapters.Clear();
			uiChapter2Journey.Clear();
			chapter2Tab.Clear();
			target2Journey.Clear();
			chapters2JourneyItemCount.Clear();
			pointRewarded.Clear();
			recommadjourneyDatas.Clear();
			chapters2Journey.Clear();
			unnecessaryRecommandJourneyTaskId.Clear();
			taskWaitList.Clear();
			taskWaitChecks.Clear();
			unlockTabIds.Clear();
			journeyDatas.Clear();
			journeyDataTargets.Clear();
			necessaryIdLoopErrorCheck.Clear();
			ClearAllReddotCache();
			InitTaskWaitData();
			bRedDotsInited = true;
			RedDotNode journeyRootRedDot = AzurWorld.RedDotMgr.RegistRedDot("JourneyTask", null, CheckShowMainJourney);
			RedDotNode newJourneyRootRedDot = AzurWorld.RedDotMgr.RegistRedDot("JourneyTask_New", null, CheckShowMainJourney);
			RedDotNode redDotNode = AzurWorld.RedDotMgr.RegistRedDot("JourneyTaskReward", null, CheckShowMainJourney);
			AzurWorld.RedDotMgr.BindLuaNode("JourneyTask_New", "JourneyTask_New");
			AzurWorld.RedDotMgr.BindLuaNode("JourneyTaskReward", "JourneyTaskReward");
			AzurWorld.RedDotMgr.RegistRedDot(REWARDREDDOTSTR, redDotNode, CheckHasReward);
			foreach (KeyValuePair<int, TDJourneyTask> item in TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance())
			{
				TDJourneyTask value = item.Value;
				if (!TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(value.tabId))
				{
					MJLog.LogError("journey_task表中的id:{0} 对应的tabId:{1}在 journey_tab表里没有 请找一下策划查一下配置", value.id, value.tabId, ELogModule.Journey);
				}
				if (value.isFirstTask == 1)
				{
					if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(value.tabId))
					{
						if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(value.tabId).isRequired == 1)
						{
							firstNecessaryJourneyId = value.id;
						}
						else
						{
							MJLog.LogError("旅途的必修的第一个任务id:{0} 的tabId在journey_tab表里不是必修 请检查一下", value.id, ELogModule.Journey);
						}
					}
					else
					{
						MJLog.LogError("旅途的必修的第一个任务id:{0} 的tabId在journey_tab表里不存在 请检查一下", value.id, ELogModule.Journey);
					}
				}
				if (!tabIds.Contains(value.tabId))
				{
					tabIds.Add(value.tabId);
				}
				List<int> param = value.param;
				for (int i = 0; i < param.Count; i++)
				{
					if (!target2Journey.ContainsKey(param.get_Item(i)))
					{
						target2Journey.Add(param.get_Item(i), value.id);
					}
				}
				if (!chapter2Tab.ContainsKey(value.chapterTitle))
				{
					chapter2Tab.Add(value.chapterTitle, value.tabId);
				}
				if (!uiChapter2Journey.ContainsKey(value.chapterTitle))
				{
					uiChapter2Journey.Add(value.chapterTitle, new List<JourneyItem>());
				}
				if (!journeyDatas.ContainsKey(value.id))
				{
					bool flag = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(value.tabId).isRequired == 1;
					bool flag2 = item.Value.isRecommend == 1;
					JourneyData value2 = new JourneyData(value.id, flag, flag2);
					journeyDatas.Add(value.id, value2);
					if (flag2 | flag)
					{
						recommadjourneyDatas.Add(value.id, value2);
					}
					List<int> param2 = value.param;
					for (int j = 0; j < param2.Count; j++)
					{
						TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(param2.get_Item(j));
						if (!journeyDataTargets.ContainsKey(param2.get_Item(j)))
						{
							JourneyDataTarget value3 = new JourneyDataTarget(param2.get_Item(j), value.id, data.targetParam, data.jumpId, flag, flag2);
							journeyDataTargets.Add(param2.get_Item(j), value3);
						}
					}
				}
				if (!unnecessaryRecommandJourneyTaskId.Contains(value.id))
				{
					bool flag3 = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(value.tabId).isRequired == 1;
					bool flag4 = item.Value.isRecommend == 1;
					if (!flag3 & flag4)
					{
						unnecessaryRecommandJourneyTaskId.Add(value.id);
					}
				}
				if (!chapters2Journey.ContainsKey(value.chapterTitle))
				{
					chapters2Journey.Add(value.chapterTitle, new List<int>());
				}
				chapters2Journey.get_Item(value.chapterTitle).Add(value.id);
				if (!chapters2JourneyItemCount.ContainsKey(value.chapterTitle))
				{
					chapters2JourneyItemCount.Add(value.chapterTitle, 0);
				}
				chapters2JourneyItemCount.get_Item(value.chapterTitle)++;
				if (value.taskType == 1)
				{
					chapters2JourneyItemCount.get_Item(value.chapterTitle) += value.param.Count;
				}
				InitReddotCache(item.Value, journeyRootRedDot, newJourneyRootRedDot, redDotNode);
			}
			foreach (KeyValuePair<int, TDJourneyPointReward> item2 in TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance())
			{
				if (item2.Value.isBigReward == 1)
				{
					maxPointVal = item2.Value.point;
					List<RewardData> list = DataUtil.ParseRewardConfig(item2.Value.reward);
					if (list.Count > 0)
					{
						bigRewardItem = list.get_Item(0).itemId;
					}
					break;
				}
			}
			tabIds.Sort((int tabIdA, int tabIdB) =>
			{
				int sort = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabIdA).sort;
				int sort2 = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabIdB).sort;
				int num2 = sort.CompareTo(sort2);
				return (num2 != 0) ? num2 : tabIdA.CompareTo(tabIdB);
			});
		}
		if (QiboSelected.Count != 0)
		{
			return;
		}
		QiboSelected.Clear();
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("ITEM_TYPE_441_PET_ITEM_RELATION"));
		for (int num = 0; num < readOnlyList.Count; num++)
		{
			if (readOnlyList.get_Item(num).Count != 2)
			{
				MJLog.LogError("请策划检查一下game表里的ITEM_TYPE_441_PET_ITEM_RELATION字段配置", ELogModule.Journey);
			}
			else
			{
				QiboSelected.Add(readOnlyList.get_Item(num).get_Item(1), readOnlyList.get_Item(num).get_Item(0));
			}
		}
	}

	private void InitTaskWaitData()
	{
		foreach (KeyValuePair<int, TDJourneyTaskTarget> item in TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance())
		{
			TryAddTaskWaitCheck(item.Key, item.Value);
		}
	}

	private void TryAddTaskWaitCheck(int journeyTargetId, TDJourneyTaskTarget target)
	{
		if (target.waitNodeId > 0)
		{
			List<int> listInt = Singleton<TableMgr>.Instance.GetListInt(target.conditionVStr);
			if (listInt != null && listInt.Count >= 2 && listInt.get_Item(0) == 12045 && !taskWaitList.Contains(journeyTargetId))
			{
				taskWaitList.Add(journeyTargetId);
				taskWaitChecks.Add(new TaskWaitCheck
				{
					taskId = listInt.get_Item(1),
					nodeId = target.waitNodeId,
					dirtyWait = false
				});
			}
		}
	}

	private void OnTaskWaitModuleTaskServerData(ETaskEvent id, VarList args)
	{
		int num = taskWaitList.IndexOf(currentTraceJourneyTargetId);
		if (num < 0 || num >= taskWaitChecks.Count)
		{
			return;
		}
		TaskWaitCheck taskWaitCheck = taskWaitChecks.get_Item(num);
		if (taskWaitCheck != null && taskWaitCheck.dirtyWait && AzurWorld.TaskMgr.CheckTaskNodeIsFinished(taskWaitCheck.taskId, taskWaitCheck.nodeId) && taskWaitRspData != null)
		{
			VarList stateVar = VarList.Get();
			stateVar.Clear();
			stateVar.AddInt(-1);
			bool flag = RefreshTraceState(taskWaitRspData, taskWaitNewCurrentTraceJourneyTargetId, ref stateVar);
			AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.UpdateJourneyTraceTask, stateVar);
			taskWaitCheck.dirtyWait = false;
			taskWaitRspData = null;
			taskWaitNewCurrentTraceJourneyTargetId = -1;
			if (flag)
			{
				VarList varList = VarList.Get();
				varList.AddInt(5);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.EndCurrTrace, varList);
			}
		}
	}

	public string GetJourneyTraceIconPath(int targetId)
	{
		if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(targetId))
		{
			if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(targetId).hud_special_icon == 1)
			{
				return "UI/Icon/JourneyTrace/tex_icon_mapnode_journey02";
			}
			return "UI/Icon/JourneyTrace/tex_icon_mapnode_journey";
		}
		return "UI/Icon/JourneyTrace/tex_icon_mapnode_journey";
	}

	private void OnEventJourneyRewardServerDataSync(EJourneyEvent id, VarList args)
	{
		int count = args.count;
		for (int i = 0; i < count; i++)
		{
			args.GetInt(i);
		}
	}

	public void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
	}

	private void OnSystemUnlockInit(ESystemUnlockEvent id, VarList args)
	{
		AzurWorld.RedDotMgr.MarkDirty("JourneyTask");
		AzurWorld.RedDotMgr.MarkDirty("JourneyTaskReward");
	}

	private void OnSystemUnlock(ESystemUnlockEvent id, VarList args)
	{
		if (args != null && args.count > 0 && args.GetInt(0) == 57)
		{
			AzurWorld.RedDotMgr.GetRedDot("JourneyTask")?.HasChildNodeActive();
			SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
			if (store != null)
			{
				AzurWorld.RedDotMgr.GetRedDotState("JourneyTask");
				store.GetSystemIsOpen(57);
			}
			AzurWorld.RedDotMgr.MarkDirty("JourneyTask");
			AzurWorld.RedDotMgr.MarkDirty("JourneyTaskReward");
		}
	}

	private void InitReddotCache(TDJourneyTask journeyTask, RedDotNode journeyRootRedDot, RedDotNode newJourneyRootRedDot, RedDotNode rewardJourneyRootRedDot)
	{
		bool flag = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(journeyTask.tabId).isRequired == 1;
		if (AzurWorld.RedDotMgr == null)
		{
			MJLog.LogError("红点系统尚未初始化 请检查逻辑时序", ELogModule.Journey);
			return;
		}
		int tabId = journeyTask.tabId;
		string journeyTabRedDotNameByTabId = GetJourneyTabRedDotNameByTabId(tabId);
		string text = "";
		if (!flag)
		{
			text = GetJourneyTabRedDotNameByTabId(tabId, isNewRedDot: true);
		}
		RedDotNode parent2;
		if (!normalReddotNameCache2journeyTab.ContainsKey(journeyTabRedDotNameByTabId))
		{
			normalReddotNameCache2journeyTab.Add(journeyTabRedDotNameByTabId, tabId);
			RedDotNode parent = (flag ? rewardJourneyRootRedDot : journeyRootRedDot);
			parent2 = AzurWorld.RedDotMgr.RegistRedDot(journeyTabRedDotNameByTabId, parent, CheckShowJourneyTabNormal);
		}
		else
		{
			parent2 = AzurWorld.RedDotMgr.GetRedDot(journeyTabRedDotNameByTabId);
		}
		string journeyRedDotNameByJourneyTaskId = GetJourneyRedDotNameByJourneyTaskId(journeyTask.id);
		if (!reddotNameCache2JourneyTask.ContainsKey(journeyRedDotNameByJourneyTaskId))
		{
			reddotNameCache2JourneyTask.Add(journeyRedDotNameByJourneyTaskId, journeyTask.id);
			AzurWorld.RedDotMgr.RegistRedDot(journeyRedDotNameByJourneyTaskId, parent2, CheckShowJourney);
		}
		if (journeyTask.taskType == 1)
		{
			foreach (int item in journeyTask.param)
			{
				if (!TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(item))
				{
					MJLog.LogError("journey_task中的id:{0}的param字段中 targetId:{1}在journey_task_target请策划检查一下", journeyTask.id, item, ELogModule.Journey);
					return;
				}
				string targetRedDotNameByParraleTargetId = GetTargetRedDotNameByParraleTargetId(item);
				if (!reddotNameCache2JourneyParallelTarget.ContainsKey(targetRedDotNameByParraleTargetId))
				{
					reddotNameCache2JourneyParallelTarget.Add(targetRedDotNameByParraleTargetId, item);
					AzurWorld.RedDotMgr.RegistRedDot(targetRedDotNameByParraleTargetId, parent2, CheckShowJourneyParraleTarget);
				}
			}
		}
		if (flag)
		{
			return;
		}
		RedDotNode parent3;
		if (!newReddotNameCache2journeyTab.ContainsKey(text))
		{
			newReddotNameCache2journeyTab.Add(text, tabId);
			parent3 = AzurWorld.RedDotMgr.RegistRedDot(text, newJourneyRootRedDot, CheckShowJourneyTabNew);
		}
		else
		{
			parent3 = AzurWorld.RedDotMgr.GetRedDot(text);
		}
		string journeyRedDotNameByJourneyTaskId2 = GetJourneyRedDotNameByJourneyTaskId(journeyTask.id, isNewRedDot: true);
		if (!newReddotNameCache2JourneyTask.ContainsKey(journeyRedDotNameByJourneyTaskId2))
		{
			newReddotNameCache2JourneyTask.Add(journeyRedDotNameByJourneyTaskId2, journeyTask.id);
			AzurWorld.RedDotMgr.RegistRedDot(journeyRedDotNameByJourneyTaskId2, parent3, CheckShowJourneyNew);
		}
		if (journeyTask.taskType != 1)
		{
			return;
		}
		foreach (int item2 in journeyTask.param)
		{
			if (!TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(item2))
			{
				MJLog.LogError("journey_task中的id:{0}的param字段中 targetId:{1}在journey_task_target请策划检查一下", journeyTask.id, item2, ELogModule.Journey);
				break;
			}
			string targetRedDotNameByParraleTargetId2 = GetTargetRedDotNameByParraleTargetId(item2, isNewRedDot: true);
			if (!newReddotNameCache2JourneyParallelTarget.ContainsKey(targetRedDotNameByParraleTargetId2))
			{
				newReddotNameCache2JourneyParallelTarget.Add(targetRedDotNameByParraleTargetId2, item2);
				AzurWorld.RedDotMgr.RegistRedDot(journeyRedDotNameByJourneyTaskId2, parent3, CheckShowJourneyParraleTargetNew);
			}
		}
	}

	private void ClearAllReddotCache()
	{
		journeyTab2NormalReddotNameCache.Clear();
		journeyTab2NewReddotNameCache.Clear();
		journeyTask2ReddotNameCache.Clear();
		journeyTask2NewReddotNameCache.Clear();
		journeyParallelTarget2ReddotNameCache.Clear();
		journeyParallelTarget2NewReddotNameCache.Clear();
		normalReddotNameCache2journeyTab.Clear();
		newReddotNameCache2journeyTab.Clear();
		reddotNameCache2JourneyTask.Clear();
		newReddotNameCache2JourneyTask.Clear();
		reddotNameCache2JourneyParallelTarget.Clear();
		newReddotNameCache2JourneyParallelTarget.Clear();
	}

	public bool CheckShowMainJourney(RedDotNode node)
	{
		return StoreManager.GetStore<SystemUnlockStore>()?.GetSystemIsOpen(57) ?? false;
	}

	public bool CheckShowJourneyTabNormal(RedDotNode node)
	{
		if (!normalReddotNameCache2journeyTab.TryGetValue(node.name, out var value))
		{
			return false;
		}
		return IsJourneyTabUnlock(value);
	}

	public bool CheckShowJourneyTabNew(RedDotNode node)
	{
		if (!newReddotNameCache2journeyTab.TryGetValue(node.name, out var value))
		{
			return false;
		}
		bool flag = IsJourneyTabUnlock(value);
		if (flag)
		{
			string journeyTabRedDotNameByTabId = GetJourneyTabRedDotNameByTabId(value);
			if (AzurWorld.RedDotMgr.GetRedDotState(journeyTabRedDotNameByTabId, isRefresh: true))
			{
				return false;
			}
		}
		return flag;
	}

	public bool CheckShowJourney(RedDotNode node)
	{
		if (!reddotNameCache2JourneyTask.TryGetValue(node.name, out var value))
		{
			return false;
		}
		bool flag = GetJourneyTaskState(value) == JourneyTaskState.CANREWARD;
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(value);
		if (flag && data.taskType != 1 && IsJourneyTaskAllAutoReward(value))
		{
			return false;
		}
		TDJourneyTab data2 = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(data.tabId);
		if (isRecommad && data.isRecommend != 1 && data2.isRequired != 1)
		{
			return false;
		}
		return flag;
	}

	public bool CheckShowJourneyNew(RedDotNode node)
	{
		if (!newReddotNameCache2JourneyTask.TryGetValue(node.name, out var value))
		{
			return false;
		}
		bool flag = isJourneyUnlock(value);
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(value);
		TDJourneyTab data2 = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(data.tabId);
		if (isRecommad && data.isRecommend != 1 && data2.isRequired != 1)
		{
			return false;
		}
		return !AzurWorld.RedDotMgr.HaveNew(node.name) & flag;
	}

	public bool CheckShowJourneyParraleTarget(RedDotNode node)
	{
		if (!reddotNameCache2JourneyParallelTarget.TryGetValue(node.name, out var value))
		{
			return false;
		}
		TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(value);
		if (data != null && data.isAutoGetReward == 1)
		{
			return false;
		}
		bool result = GetJourneyTaskServerTargetState(value) == JourneyTargetState.CANREWARD;
		TDJourneyTask data2 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(GetJourneyIdByTargetId(value));
		TDJourneyTab data3 = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(data2.tabId);
		if (isRecommad && data2.isRecommend != 1 && data3.isRequired != 1)
		{
			return false;
		}
		return result;
	}

	public bool CheckShowJourneyParraleTargetNew(RedDotNode node)
	{
		if (!newReddotNameCache2JourneyParallelTarget.TryGetValue(node.name, out var value))
		{
			return false;
		}
		bool flag = isJourneyTargetUnlock(value);
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(GetJourneyIdByTargetId(value));
		TDJourneyTab data2 = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(data.tabId);
		if (isRecommad && data.isRecommend != 1 && data2.isRequired != 1)
		{
			return false;
		}
		return !AzurWorld.RedDotMgr.HaveNew(node.name) & flag;
	}

	public bool CheckHasReward(RedDotNode node)
	{
		return HasBottomReward();
	}

	private bool IsJourneyTaskAllAutoReward(int journeyTaskId)
	{
		List<int> param = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyTaskId).param;
		if (param == null || param.Count == 0)
		{
			return false;
		}
		foreach (int item in param)
		{
			TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(item);
			if (data == null || data.isAutoGetReward != 1)
			{
				return false;
			}
		}
		return true;
	}

	public string GetJourneyTabRedDotNameByTabId(int tabId, bool isNewRedDot = false)
	{
		if (isNewRedDot)
		{
			if (!journeyTab2NewReddotNameCache.ContainsKey(tabId))
			{
				journeyTab2NewReddotNameCache.set_Item(tabId, string.Format("{0}_New_Tab_{1}", "JourneyTask", tabId));
			}
			return journeyTab2NewReddotNameCache.get_Item(tabId);
		}
		if (!journeyTab2NormalReddotNameCache.ContainsKey(tabId))
		{
			journeyTab2NormalReddotNameCache.set_Item(tabId, string.Format("{0}_Normal_Tab_{1}", "JourneyTask", tabId));
		}
		return journeyTab2NormalReddotNameCache.get_Item(tabId);
	}

	public string GetJourneyRedDotNameByJourneyTaskId(int journeyId, bool isNewRedDot = false)
	{
		if (isNewRedDot)
		{
			if (!journeyTask2NewReddotNameCache.ContainsKey(journeyId))
			{
				journeyTask2NewReddotNameCache.set_Item(journeyId, string.Format("{0}_New_Journey_{1}", "JourneyTask", journeyId));
			}
			return journeyTask2NewReddotNameCache.get_Item(journeyId);
		}
		if (!journeyTask2ReddotNameCache.ContainsKey(journeyId))
		{
			journeyTask2ReddotNameCache.set_Item(journeyId, string.Format("{0}_Normal_Journey_{1}", "JourneyTask", journeyId));
		}
		return journeyTask2ReddotNameCache.get_Item(journeyId);
	}

	public string GetTargetRedDotNameByParraleTargetId(int targetId, bool isNewRedDot = false)
	{
		if (isNewRedDot)
		{
			if (!journeyParallelTarget2NewReddotNameCache.ContainsKey(targetId))
			{
				journeyParallelTarget2NewReddotNameCache.set_Item(targetId, string.Format("{0}_New_Parrale_Target_{1}", "JourneyTask", targetId));
			}
			return journeyParallelTarget2NewReddotNameCache.get_Item(targetId);
		}
		if (!journeyParallelTarget2ReddotNameCache.ContainsKey(targetId))
		{
			journeyParallelTarget2ReddotNameCache.set_Item(targetId, string.Format("{0}_Normal_Parrale_Target_{1}", "JourneyTask", targetId));
		}
		return journeyParallelTarget2ReddotNameCache.get_Item(targetId);
	}

	public void RefreshAllReddot()
	{
		foreach (KeyValuePair<int, List<JourneyItem>> item in uiChapter2Journey)
		{
			RefreshJourneyReddotCorrespondingChapter(item.Value);
		}
	}

	public void RefreshJourneyReddotCorrespondingChapter(List<JourneyItem> journeyItems)
	{
		foreach (JourneyItem journeyItem in journeyItems)
		{
			if (journeyItem.taskType == JourneyTaskType.Parallel)
			{
				if (journeyItem.type == JourneyItemType.Target)
				{
					RefreshParraleJourneyRedDot(journeyItem.targetId);
				}
				else if (journeyItem.type == JourneyItemType.Task)
				{
					RefreshJourneyRedDot(journeyItem.journeyId);
				}
			}
			else if (journeyItem.taskType == JourneyTaskType.Linear)
			{
				RefreshJourneyRedDot(journeyItem.journeyId);
			}
		}
	}

	public void RefreshJourneyRedDot(int jounrenyTaskId)
	{
		string journeyRedDotNameByJourneyTaskId = GetJourneyRedDotNameByJourneyTaskId(jounrenyTaskId);
		string journeyRedDotNameByJourneyTaskId2 = GetJourneyRedDotNameByJourneyTaskId(jounrenyTaskId, isNewRedDot: true);
		AzurWorld.RedDotMgr.MarkDirty(journeyRedDotNameByJourneyTaskId);
		AzurWorld.RedDotMgr.MarkDirty(journeyRedDotNameByJourneyTaskId2);
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(jounrenyTaskId);
		if (data != null)
		{
			RefreshJourneyTabRedDot(data.tabId);
		}
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.NewJourneyTaskTypeRefresh);
	}

	public void RefreshParraleJourneyRedDot(int jounrenyTargetId)
	{
		string targetRedDotNameByParraleTargetId = GetTargetRedDotNameByParraleTargetId(jounrenyTargetId);
		string targetRedDotNameByParraleTargetId2 = GetTargetRedDotNameByParraleTargetId(jounrenyTargetId, isNewRedDot: true);
		AzurWorld.RedDotMgr.MarkDirty(targetRedDotNameByParraleTargetId);
		AzurWorld.RedDotMgr.MarkDirty(targetRedDotNameByParraleTargetId2);
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(GetJourneyIdByTargetId(jounrenyTargetId));
		if (data != null)
		{
			RefreshJourneyTabRedDot(data.tabId);
		}
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.NewJourneyTaskTypeRefresh);
	}

	private void RefreshJourneyTabRedDot(int tabId)
	{
		AzurWorld.RedDotMgr.MarkDirty(GetJourneyTabRedDotNameByTabId(tabId));
		if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabId).isRequired != 1)
		{
			AzurWorld.RedDotMgr.MarkDirty(GetJourneyTabRedDotNameByTabId(tabId, isNewRedDot: true));
		}
	}

	public void GetChapterBothSideReddot(int tabId, int chapter, out bool leftReddot, out bool rightReddot)
	{
		leftReddot = false;
		rightReddot = false;
		List<int> allUnLockChapterByTabId = GetAllUnLockChapterByTabId(tabId);
		if (!allUnLockChapterByTabId.Contains(chapter))
		{
			MJLog.LogError("chapterId:{0} 不存在于已解锁的缓存中，请检查一下表journey_task看表里是不是有这个字段 有的话 检查一下是不是逻辑问题", chapter, ELogModule.Journey);
			return;
		}
		int num = -1;
		int num2 = allUnLockChapterByTabId.IndexOf(chapter);
		if (0 < num2)
		{
			num = num2 - 1;
			for (int i = 0; i < num; i++)
			{
				if (IsHasCanRewardInChapter(allUnLockChapterByTabId.get_Item(i)))
				{
					leftReddot = true;
					break;
				}
			}
		}
		if (num2 >= allUnLockChapterByTabId.Count - 1)
		{
			return;
		}
		for (int j = num2 + 1; j < allUnLockChapterByTabId.Count; j++)
		{
			if (IsHasCanRewardInChapter(allUnLockChapterByTabId.get_Item(j)))
			{
				rightReddot = true;
				break;
			}
		}
	}
}
