using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData : IClass
{
	protected List<GameEventRewardState> m_rewardStateList;

	protected Dictionary<int, bool> _isNewDic;

	protected Dictionary<int, ActivityReward> _activityRewardData;

	protected bool mHasGetShareReward;

	public int ID { get; private set; }

	public uint StartTime { get; private set; }

	public uint EndTime { get; private set; }

	public uint QuickUnlockStatus { get; private set; }

	public bool HasEventData { get; private set; }

	public string FakeTime { get; private set; }

	public ActivityType Type { get; private set; }

	public IReadOnlyDictionary<int, bool> IsNewList => _isNewDic;

	public IReadOnlyDictionary<int, ActivityReward> ActivityRewardData => _activityRewardData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void InitEvent(int id, ActivityType eType)
	{
		ID = id;
		Type = eType;
		m_rewardStateList = new List<GameEventRewardState>();
		_isNewDic = new Dictionary<int, bool>();
		_activityRewardData = new Dictionary<int, ActivityReward>();
		InitReward();
	}

	public virtual void Populate(ActivityConf data)
	{
		StartTime = data.startTime;
		EndTime = data.endTime;
		FakeTime = "";
	}

	public virtual void PopulateEventData(Activity activityData)
	{
		SyncReward(activityData.rewards);
		QuickUnlockStatus = activityData.quickUnlockStatus;
		if (activityData.data != null)
		{
			HasEventData = true;
		}
		if (activityData.appShareRewardFetched == 1)
		{
			mHasGetShareReward = true;
		}
		else
		{
			mHasGetShareReward = false;
		}
	}

	public virtual void OnReset()
	{
		ID = 0;
		StartTime = 0u;
		EndTime = 0u;
		HasEventData = false;
		Type = (ActivityType)0;
		_isNewDic?.Clear();
		_activityRewardData?.Clear();
		m_rewardStateList?.Clear();
	}

	public int GetActId()
	{
		return ID;
	}

	public virtual bool IsShow()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (data == null || data.show == 0)
		{
			return false;
		}
		if (!CheckCanPreShow())
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(34))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(data.eventClosed) && WorldAdapter.CheckConditionIsComplete(data.eventClosed, isGroup: true))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(data.condition) && !WorldAdapter.CheckConditionIsComplete(data.condition, isGroup: true) && data.unlockShow != 1)
		{
			return false;
		}
		double now = TimeUtility.Now;
		double num = 0.0;
		if (AzurWorld.CommonTimeManager.TryGetStartTime(data.timelimit, out var startTime))
		{
			num = startTime;
		}
		double num2 = 0.0;
		if (AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			num2 = endTime;
		}
		if (now >= num)
		{
			return now <= num2;
		}
		return false;
	}

	public virtual bool IsFinishClose()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (data == null)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(data.eventClosed))
		{
			return WorldAdapter.CheckConditionIsComplete(data.eventClosed, isGroup: true);
		}
		return false;
	}

	public virtual bool IsActivityCompleted()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (data == null)
		{
			return false;
		}
		if (data.endTaskId > 0 && AzurWorld.TaskMgr != null && AzurWorld.TaskMgr.IsFinishTask(data.endTaskId))
		{
			return true;
		}
		return false;
	}

	public virtual bool IsUnlock()
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(34))
		{
			return false;
		}
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (data == null)
		{
			return false;
		}
		if (QuickUnlockStatus == 1)
		{
			return true;
		}
		bool result = true;
		if (!string.IsNullOrEmpty(data.condition))
		{
			result = WorldAdapter.CheckConditionIsComplete(data.condition, isGroup: true);
		}
		return result;
	}

	public bool IsGuideTaskFinished()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (data == null || data.guideTaskId <= 0)
		{
			return true;
		}
		if (AzurWorld.TaskMgr == null)
		{
			return true;
		}
		return AzurWorld.TaskMgr.IsFinishTask(data.guideTaskId);
	}

	public bool CheckCanPreShow()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (!string.IsNullOrEmpty(data.preShowCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(data.preShowCondition, isGroup: true);
		}
		return true;
	}

	public virtual bool IsShowPreUnlock()
	{
		if (IsUnlock())
		{
			return false;
		}
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (data == null)
		{
			return false;
		}
		bool result = false;
		if (!string.IsNullOrEmpty(data.quickUnlock))
		{
			result = WorldAdapter.CheckConditionIsComplete(data.quickUnlock, isGroup: true);
		}
		return result;
	}

	public bool IsValid()
	{
		double now = TimeUtility.Now;
		if (IsUnlock() && (double)StartTime <= now)
		{
			return (double)EndTime >= now;
		}
		return false;
	}

	public bool IsTimeValid()
	{
		double now = TimeUtility.Now;
		if ((double)StartTime <= now)
		{
			return (double)EndTime >= now;
		}
		return false;
	}

	public bool CanParticipateIn()
	{
		if (IsValid())
		{
			return CheckIfHasEventData();
		}
		return false;
	}

	public bool CheckIfHasEventData()
	{
		return HasEventData;
	}

	public bool IsConditionComplete()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		if (!string.IsNullOrEmpty(data.condition))
		{
			return WorldAdapter.CheckConditionIsComplete(data.condition, isGroup: true);
		}
		return true;
	}

	public GameEventRewardState GetGameEventRewardState(int rewardId)
	{
		foreach (GameEventRewardState rewardState in m_rewardStateList)
		{
			if (rewardState.reward_id == rewardId)
			{
				return rewardState;
			}
		}
		return null;
	}

	public List<GameEventRewardState> GetAllRewardStates()
	{
		return m_rewardStateList;
	}

	public int GetFirstFinishOrProcessIndex()
	{
		if (m_rewardStateList == null)
		{
			return 0;
		}
		int result = 0;
		for (int i = 0; i < m_rewardStateList.Count; i++)
		{
			GameEventRewardState gameEventRewardState = m_rewardStateList.get_Item(i);
			if (gameEventRewardState.reward_state == ActivityRewardState.ArsFinish || gameEventRewardState.reward_state == ActivityRewardState.ArsNone)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void InitReward()
	{
		foreach (KeyValuePair<int, TDGameEventsReward> item2 in TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance())
		{
			TDGameEventsReward value = item2.Value;
			if (value.groupId == ID)
			{
				GameEventRewardState item = new GameEventRewardState
				{
					reward_id = value.id,
					reward_group_id = value.groupId,
					reward_val = 0,
					reward_show_type = value.showType,
					reward_state = ActivityRewardState.ArsNone
				};
				m_rewardStateList.Add(item);
			}
		}
		InitRedPointData();
	}

	public void SyncReward(List<ActivityReward> rewardsData)
	{
		if (rewardsData == null)
		{
			return;
		}
		foreach (ActivityReward rewardsDatum in rewardsData)
		{
			int id = (int)rewardsDatum.id;
			GameEventRewardState gameEventRewardState = GetGameEventRewardState(id);
			if (gameEventRewardState != null)
			{
				gameEventRewardState.reward_state = rewardsDatum.state;
				gameEventRewardState.reward_val = (int)rewardsDatum.val;
				gameEventRewardState.flag = (int)rewardsDatum.flag;
			}
		}
		InitRedPointData();
	}

	public bool HasGetAnyReward()
	{
		for (int i = 0; i < m_rewardStateList.Count; i++)
		{
			if (m_rewardStateList.get_Item(i).reward_state == ActivityRewardState.ArsFinish)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsGetAllReward()
	{
		bool result = true;
		for (int i = 0; i < m_rewardStateList.Count; i++)
		{
			if (m_rewardStateList.get_Item(i).reward_state != ActivityRewardState.ArsRewarded)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public bool IsCanSee()
	{
		if (Type == ActivityType.AtDailySign)
		{
			if (!CanParticipateIn())
			{
				return false;
			}
		}
		else if (!IsShow())
		{
			return false;
		}
		return true;
	}

	public virtual bool CheckRedDot(RedDotNode node)
	{
		if (!IsCanSee())
		{
			return false;
		}
		if (!GetRedState())
		{
			return GetPtShopRedState();
		}
		return true;
	}

	public bool CheckRedDot()
	{
		if (!GetRedState())
		{
			return GetPtShopRedState();
		}
		return true;
	}

	public bool CheckGameEventNew(RedDotNode node)
	{
		if (Type == ActivityType.AtDailySign)
		{
			return false;
		}
		if (!IsCanSee())
		{
			return false;
		}
		return !AzurWorld.RedDotMgr.HaveNew(node.name);
	}

	private void InitRedPointData()
	{
		foreach (GameEventRewardState rewardState in m_rewardStateList)
		{
			_isNewDic.set_Item(rewardState.reward_show_type, false);
		}
		foreach (GameEventRewardState rewardState2 in m_rewardStateList)
		{
			if (rewardState2.reward_state == ActivityRewardState.ArsFinish)
			{
				_isNewDic.set_Item(rewardState2.reward_show_type, true);
			}
		}
	}

	public bool HasNewRedPoint()
	{
		foreach (KeyValuePair<int, bool> item in _isNewDic)
		{
			if (item.Value)
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool GetRedState()
	{
		IsUnlock();
		return false;
	}

	public bool GetPtShopRedState()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		double num = 0.0;
		if (data.ptShopId > 0 && data.ptCurrencyId > 0)
		{
			List<int> shopIdsByGroupId = TDShopGroupTable.GetShopIdsByGroupId(data.ptShopId);
			if (shopIdsByGroupId.Count > 0)
			{
				TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopIdsByGroupId.get_Item(0));
				if (AzurWorld.CommonTimeManager.TryGetEndTime(data2.timelimit, out var endTime))
				{
					num = endTime;
				}
			}
		}
		if (num > 0.0 && TimeUtility.IsCrossDay($"IsShowPtShop_{ID}"))
		{
			double nowServer = TimeUtility.NowServer;
			if (nowServer < num)
			{
				int num2 = TDGameTable.QueryInt(ConstType.PTSHOP_TRADE_NOTICE);
				if (nowServer > num - (double)(num2 * 24 * 60 * 60))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckHasGetShareReward()
	{
		return mHasGetShareReward;
	}
}
