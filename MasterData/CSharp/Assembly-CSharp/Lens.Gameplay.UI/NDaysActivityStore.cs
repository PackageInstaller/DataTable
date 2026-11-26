using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class NDaysActivityStore : BaseStore
{
	public class NDaysActivityStoreSortComparer : IComparer<int>
	{
		private readonly NDaysActivityStore m_module;

		public NDaysActivityStoreSortComparer(NDaysActivityStore module)
		{
			m_module = module;
		}

		public int Compare(int targetIdA, int targetIdB)
		{
			if (targetIdA == targetIdB)
			{
				return 0;
			}
			ETargetState state = m_module.GetTargetStateByTargetId(targetIdA).state;
			ETargetState state2 = m_module.GetTargetStateByTargetId(targetIdB).state;
			bool flag = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(targetIdA).isTop == 1;
			bool flag2 = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(targetIdB).isTop == 1;
			int sortid = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(targetIdA).sortid;
			int sortid2 = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(targetIdB).sortid;
			if (state != ETargetState.Rewarded && state2 == ETargetState.Rewarded)
			{
				return -1;
			}
			if (state == ETargetState.Rewarded && state2 != ETargetState.Rewarded)
			{
				return 1;
			}
			if (flag && !flag2)
			{
				return -1;
			}
			if (!flag & flag2)
			{
				return 1;
			}
			if (state == ETargetState.Rewarding && state2 != ETargetState.Rewarding)
			{
				return -1;
			}
			if (state != ETargetState.Rewarding && state2 == ETargetState.Rewarding)
			{
				return 1;
			}
			int num = sortid.CompareTo(sortid2);
			if (num != 0)
			{
				return num;
			}
			return targetIdA.CompareTo(targetIdB);
		}
	}

	private int defualtGroupId = -1;

	private const int gameEventId = 70001;

	private const string gameEventReddotRecord = "GameAct_New_70001";

	private List<int> dayIds = new List<int>();

	private List<int> dayGroupIds = new List<int>();

	private List<int> rewardIds = new List<int>();

	private Dictionary<int, List<int>> dayGroup2NormalTargets = new Dictionary<int, List<int>>();

	private Dictionary<int, int> group2day = new Dictionary<int, int>();

	private Dictionary<int, int> day2Group = new Dictionary<int, int>();

	private Dictionary<int, TargetState> target2State = new Dictionary<int, TargetState>();

	private Dictionary<int, EDayState> dayGroupState = new Dictionary<int, EDayState>();

	private Dictionary<int, ETotalRewardState> rewardStates = new Dictionary<int, ETotalRewardState>();

	private Dictionary<int, bool> dayHasReward = new Dictionary<int, bool>();

	private List<int> tempReward = new List<int>();

	private int totalCompleteNum;

	private int unlockDay = -1;

	private NDaysActivityStoreSortComparer m_nDaysActivityStoreSortComparer;

	public void OnSocket_10772(int errorCode, SCNDayInfoSync info)
	{
		StoreManager.GetStore<NDaysActivityStore>();
		bool flag = false;
		if (info.ShouldSerializeUnlockDay())
		{
			flag = true;
			unlockDay = (int)info.unlockDay;
		}
		if (info.ShouldSerializeTotalCount())
		{
			totalCompleteNum = (int)info.totalCount;
		}
		List<NDayTargetTotalInfo> totalInfos = info.totalInfos;
		foreach (NDayTargetActivity targetInfo in info.targetInfos)
		{
			if (target2State.TryGetValue((int)targetInfo.id, out var value))
			{
				ETargetState state = (ETargetState)targetInfo.state;
				int progress = (int)targetInfo.progress;
				if (unlockDay < value.day)
				{
					state = ETargetState.Lock;
					progress = 0;
				}
				value.Update(progress, (int)targetInfo.progress, state, (ETargetState)targetInfo.state);
				target2State.set_Item((int)targetInfo.id, value);
			}
		}
		if (flag)
		{
			for (int i = 1; i <= unlockDay; i++)
			{
				if (!day2Group.TryGetValue(i, out var value2))
				{
					continue;
				}
				foreach (int item in GetTargetByGroup(value2))
				{
					if (target2State.TryGetValue(item, out var value3))
					{
						value3.Update(value3.serverProgress, value3.serverProgress, value3.serverState, value3.serverState);
						target2State.set_Item(item, value3);
					}
				}
			}
		}
		foreach (NDayTargetTotalInfo item2 in totalInfos)
		{
			if (rewardStates.ContainsKey((int)item2.id))
			{
				rewardStates.set_Item((int)item2.id, (ETotalRewardState)item2.state);
			}
		}
		foreach (int dayId in dayIds)
		{
			int day = TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetData(dayId).day;
			int key = TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetData(dayId).group;
			if (unlockDay >= day && dayGroupState.ContainsKey(key))
			{
				dayGroupState.set_Item(key, EDayState.UnLock);
			}
		}
		int num = -1;
		foreach (KeyValuePair<int, EDayState> item3 in dayGroupState)
		{
			if (item3.Value != EDayState.Lock)
			{
				int num2 = group2day.get_Item(item3.Key);
				if (num2 > num)
				{
					num = num2;
					defualtGroupId = item3.Key;
				}
				continue;
			}
			break;
		}
		foreach (KeyValuePair<int, List<int>> dayGroup2NormalTarget in dayGroup2NormalTargets)
		{
			List<int> value4 = dayGroup2NormalTarget.Value;
			int num3 = 0;
			if (dayHasReward.ContainsKey(dayGroup2NormalTarget.Key))
			{
				dayHasReward.set_Item(dayGroup2NormalTarget.Key, false);
			}
			foreach (int item4 in value4)
			{
				if (!target2State.ContainsKey(item4))
				{
					continue;
				}
				if (target2State.get_Item(item4).state == ETargetState.Rewarded)
				{
					num3++;
				}
				else if (target2State.get_Item(item4).state == ETargetState.Rewarding)
				{
					if (dayHasReward.ContainsKey(dayGroup2NormalTarget.Key) && dayGroupState.get_Item(dayGroup2NormalTarget.Key) == EDayState.UnLock)
					{
						dayHasReward.set_Item(dayGroup2NormalTarget.Key, true);
					}
					defualtGroupId = dayGroup2NormalTarget.Key;
				}
			}
			if (num3 == value4.Count && dayGroupState.ContainsKey(dayGroup2NormalTarget.Key))
			{
				dayGroupState.set_Item(dayGroup2NormalTarget.Key, EDayState.Complete);
				if (dayHasReward.ContainsKey(dayGroup2NormalTarget.Key))
				{
					dayHasReward.set_Item(dayGroup2NormalTarget.Key, false);
				}
			}
		}
		SortGroupTargets();
		LuaShitManager.GameStore.DoAction("call", "gameStore_nDayActivityRefresh");
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_New_70001", t2: true);
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{70001}");
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
		EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.gameEventReward);
	}

	public void ReqNDayReward(int type, int param)
	{
		CSNDayRewardReq cSNDayRewardReq = ProtoFactory.Get<CSNDayRewardReq>();
		cSNDayRewardReq.rewardType = (uint)type;
		if (type == 0)
		{
			int groupId = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(param).group;
			int dayByGroupId = GetDayByGroupId(groupId);
			cSNDayRewardReq.rewardParam = (uint)dayByGroupId;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoGetNDayReward, cSNDayRewardReq, (int errorCode, object rspData) =>
		{
			Rewards rewards = rspData as Rewards;
			Action action = () =>
			{
				LuaShitManager.GameStore.DoAction("call", "gameStore_nDayActivityReqRewardCloseCallBack");
				AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{70001}");
				AzurWorld.RedDotMgr.MarkDirty("GameAct");
				EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.gameEventReward);
			};
			if (rewards == null || rewards.rewards == null || rewards.rewards.Count <= 0)
			{
				action?.Invoke();
			}
			else
			{
				AzurWorld.RewardManager.ShowFullPageReward(rewards.rewards, action, null);
			}
		}, isMask: false);
	}

	public void ReqTotalReward()
	{
		CSNDayRewardReq cSNDayRewardReq = ProtoFactory.Get<CSNDayRewardReq>();
		cSNDayRewardReq.rewardType = 1u;
		cSNDayRewardReq.rewardParam = (uint)rewardIds.get_Item(0);
		NetManager.SendMessage(CSProtoIDType.CSProtoGetNDayReward, cSNDayRewardReq, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				Rewards rewards = rspData as Rewards;
				Action action = () =>
				{
					LuaShitManager.GameStore.DoAction("call", "gameStore_nDayActivityReqRewardCloseCallBack");
					AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{70001}");
					AzurWorld.RedDotMgr.MarkDirty("GameAct");
					EventAdapter<EGameEventEvent>.GetInstance().Dispatch(EGameEventEvent.gameEventReward);
				};
				if (rewards == null || rewards.rewards == null || rewards.rewards.Count <= 0)
				{
					action?.Invoke();
				}
				else
				{
					AzurWorld.RewardManager.ShowFullPageReward(rewards.rewards, action, null);
				}
			}
		}, isMask: false);
	}

	public static NDaysActivityStore GetInstance()
	{
		return StoreManager.GetStore<NDaysActivityStore>();
	}

	public int GetDefaultGroupId()
	{
		return defualtGroupId;
	}

	public List<int> GetDayIds()
	{
		return dayGroupIds;
	}

	public List<int> GetRewardIds()
	{
		return rewardIds;
	}

	public List<int> GetTargetByGroup(int groupId)
	{
		if (!dayGroup2NormalTargets.ContainsKey(groupId))
		{
			return new List<int>();
		}
		return dayGroup2NormalTargets.get_Item(groupId);
	}

	public EDayState GetDayState(int groupId)
	{
		if (!dayGroupState.ContainsKey(groupId))
		{
			return EDayState.Lock;
		}
		return dayGroupState.get_Item(groupId);
	}

	public TargetState GetTargetStateByTargetId(int targetId)
	{
		if (!target2State.ContainsKey(targetId))
		{
			return new TargetState(-1, -1, "", -1, _isTop: false);
		}
		return target2State.get_Item(targetId);
	}

	public ETotalRewardState GetRewardStateByRewardId(int rewardId)
	{
		if (!rewardStates.ContainsKey(rewardId))
		{
			return ETotalRewardState.Unahieved;
		}
		return rewardStates.get_Item(rewardId);
	}

	public int GetRewardGoalNum(int rewardId)
	{
		if (!TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().HasKey(rewardId))
		{
			return 0;
		}
		return TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetData(rewardId).count;
	}

	public int TotalCompletedNum()
	{
		return totalCompleteNum;
	}

	public bool IsGroupComplete(int group)
	{
		if (!dayGroupState.ContainsKey(group))
		{
			return false;
		}
		return dayGroupState.get_Item(group) == EDayState.Complete;
	}

	public int GetDayByGroupId(int groupId)
	{
		foreach (KeyValuePair<int, TDSevenDayTargetGroup> item in TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetInstance())
		{
			if (item.Value.group == groupId)
			{
				return item.Value.day;
			}
		}
		MJLog.LogError("传递的group:{0}在seven_day_target_group中没有对应数据 请检查逻辑", groupId, ELogModule.Activity);
		return -1;
	}

	public bool HasRewardByDay(int group)
	{
		if (!dayHasReward.ContainsKey(group))
		{
			return false;
		}
		return dayHasReward.get_Item(group);
	}

	public bool HasRewardAnyDay()
	{
		foreach (KeyValuePair<int, bool> item in dayHasReward)
		{
			if (item.Value)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllComplete()
	{
		int num = 0;
		foreach (KeyValuePair<int, EDayState> item in dayGroupState)
		{
			if (item.Value == EDayState.Complete)
			{
				num++;
			}
		}
		bool flag = num == dayGroupState.Count;
		int num2 = 0;
		foreach (KeyValuePair<int, ETotalRewardState> rewardState in rewardStates)
		{
			if (rewardState.Value == ETotalRewardState.Gained)
			{
				num2++;
			}
		}
		return (num2 == rewardStates.Count) & flag;
	}

	public List<string> GetActivitDesc()
	{
		List<string> list = new List<string>();
		int key = 0;
		if (rewardIds.Count > 0)
		{
			key = rewardIds.get_Item(0);
		}
		string item = string.Empty;
		string item2 = string.Empty;
		string item3 = string.Empty;
		int key2 = day2Group.get_Item(7);
		List<int> list2 = dayGroup2NormalTargets.get_Item(key2);
		for (int i = 0; i < list2.Count; i++)
		{
			TDSevenDayTarget data = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(list2.get_Item(i));
			if (data.isTop == 1)
			{
				item3 = TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(DataUtil.ParseRewardConfig(data.reward).get_Item(0).itemId).name.value;
				break;
			}
		}
		foreach (RewardData item4 in DataUtil.ParseRewardConfig(TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetData(key).showreward))
		{
			if (item4.itemType == 1)
			{
				item = TDBaseTable<TDHeroTable, TDHero, int>.GetData(item4.itemId).name.value;
			}
			else if (item4.itemType == 9)
			{
				item2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item4.itemId).name.value;
			}
		}
		list.Add(item);
		list.Add(item2);
		list.Add(item3);
		return list;
	}

	public override void Clear()
	{
		target2State.Clear();
		dayGroupState.Clear();
	}

	public override void Initialize()
	{
		if (dayGroupState.Count > 0)
		{
			return;
		}
		m_nDaysActivityStoreSortComparer = new NDaysActivityStoreSortComparer(this);
		dayIds.Clear();
		dayGroupIds.Clear();
		rewardIds.Clear();
		dayHasReward.Clear();
		dayGroup2NormalTargets.Clear();
		target2State.Clear();
		dayGroupState.Clear();
		rewardStates.Clear();
		group2day.Clear();
		day2Group.Clear();
		TDSevenDayTargetGroupTable instance = TDBaseTable<TDSevenDayTargetGroupTable, TDSevenDayTargetGroup, int>.GetInstance();
		TDSevenDayTargetTable instance2 = TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance();
		TDSevenDayTargetRewardTable instance3 = TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance();
		foreach (KeyValuePair<int, TDSevenDayTargetGroup> item in instance)
		{
			dayIds.Add(item.Value.id);
			dayHasReward.Add(item.Value.group, value: false);
			dayGroupIds.Add(item.Value.group);
			dayGroupState.Add(item.Value.group, EDayState.Lock);
			dayGroup2NormalTargets.Add(item.Value.group, new List<int>());
			group2day.Add(item.Value.group, item.Value.day);
			day2Group.Add(item.Value.day, item.Value.group);
		}
		foreach (KeyValuePair<int, TDSevenDayTarget> item2 in instance2)
		{
			if (dayGroup2NormalTargets.ContainsKey(item2.Value.group))
			{
				dayGroup2NormalTargets.get_Item(item2.Value.group).Add(item2.Value.id);
			}
			int day = -1;
			if (group2day.ContainsKey(item2.Value.group))
			{
				day = group2day.get_Item(item2.Value.group);
			}
			target2State.Add(item2.Value.id, new TargetState(item2.Value.id, item2.Value.param, item2.Value.reward, day, item2.Value.isTop == 1));
		}
		foreach (KeyValuePair<int, TDSevenDayTargetReward> item3 in instance3)
		{
			rewardIds.Add(item3.Value.id);
			rewardStates.Add(item3.Value.id, ETotalRewardState.Unahieved);
		}
	}

	public int GetJumpId(int targetId)
	{
		return TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(targetId).jump;
	}

	private void SortGroupTargets()
	{
		foreach (KeyValuePair<int, List<int>> dayGroup2NormalTarget in dayGroup2NormalTargets)
		{
			dayGroup2NormalTarget.Value.Sort(m_nDaysActivityStoreSortComparer);
		}
	}

	public ETotalRewardState GetTotalState()
	{
		int key = 0;
		if (rewardIds.Count > 0)
		{
			key = rewardIds.get_Item(0);
		}
		if (!rewardStates.ContainsKey(key))
		{
			return ETotalRewardState.Unahieved;
		}
		return rewardStates.get_Item(key);
	}

	public List<int> GetRewardItemData()
	{
		tempReward.Clear();
		if (rewardIds.Count > 0)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetData(rewardIds.get_Item(0)).showreward);
			if (list.Count > 0)
			{
				tempReward.Add(list.get_Item(0).itemType);
				tempReward.Add(list.get_Item(0).itemId);
				if (list.Count > 1)
				{
					tempReward.Add(list.get_Item(1).itemType);
					tempReward.Add(list.get_Item(1).itemId);
				}
			}
		}
		return tempReward;
	}
}
