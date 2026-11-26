using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

[CSPage("pageScenarioQuestReward")]
public class PageScenarioQuestReward : Page, IEscSystem, IUISystem, ITopBarRefreshable, IModuleEventSystem<EScenarioQuestPageEvent>
{
	public class RewardInfo
	{
		public int id;

		public int groupId;

		public ActivityRewardState state;

		public List<RewardData> rewards = new List<RewardData>();
	}

	private const string MODULE_SCENARIO_QUEST_REWARD = "moduleScenarioQuestReward";

	private UIBindingBinderWrap<ModuleScenarioQuestReward> m_moduleScenarioQuestReward;

	private int _totalScore;

	private Dictionary<int, Dictionary<int, RewardInfo>> _rewardInfo = new Dictionary<int, Dictionary<int, RewardInfo>>();

	private int _timerId = -1;

	private bool _isGettingReward;

	private readonly List<uint> _pendingRewardIds = new List<uint>();

	protected virtual float RewardPopupDelay => 0.7f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleScenarioQuestReward = new UIBindingBinderWrap<ModuleScenarioQuestReward>("moduleScenarioQuestReward", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleScenarioQuestReward.Dispose();
	}

	public override void Created()
	{
		InitData();
		RefreshScoreData();
		m_moduleScenarioQuestReward.Value.SetData(_totalScore, _rewardInfo);
	}

	public override void OnClose()
	{
		base.OnClose();
		if (_timerId >= 0)
		{
			TimerMgr.instance.Stop(_timerId);
			_timerId = -1;
		}
		_pendingRewardIds.Clear();
		_isGettingReward = false;
	}

	private void InitData()
	{
		_rewardInfo?.Clear();
		foreach (KeyValuePair<int, Dictionary<int, ActivityRewardState>> eventReward in AzurWorld.scenarioManager.GlobalData.EventRewards)
		{
			int key = eventReward.Key;
			Dictionary<int, ActivityRewardState> value = eventReward.Value;
			if (!_rewardInfo.ContainsKey(key))
			{
				_rewardInfo.set_Item(key, new Dictionary<int, RewardInfo>());
			}
			foreach (KeyValuePair<int, ActivityRewardState> item in value)
			{
				int key2 = item.Key;
				ActivityRewardState value2 = item.Value;
				TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(key2);
				if (data == null)
				{
					MJLog.LogError("未获取到奖励配置数据，ID：{0}", key2);
					continue;
				}
				RewardInfo value3 = new RewardInfo
				{
					id = key2,
					state = value2,
					rewards = RewardUtil.GetRewardDataList(data.rewardShow),
					groupId = data.showType
				};
				_rewardInfo.get_Item(key).set_Item(key2, value3);
			}
		}
	}

	private void RefreshData()
	{
		foreach (KeyValuePair<int, Dictionary<int, ActivityRewardState>> eventReward in AzurWorld.scenarioManager.GlobalData.EventRewards)
		{
			int key = eventReward.Key;
			Dictionary<int, ActivityRewardState> value = eventReward.Value;
			if (!_rewardInfo.ContainsKey(key))
			{
				_rewardInfo.set_Item(key, new Dictionary<int, RewardInfo>());
			}
			foreach (KeyValuePair<int, ActivityRewardState> item in value)
			{
				int key2 = item.Key;
				if (_rewardInfo.get_Item(key).TryGetValue(key2, out var value2))
				{
					value2.state = item.Value;
				}
			}
		}
	}

	private void RefreshScoreData()
	{
		int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(curSelectionID);
		if (data == null)
		{
			_totalScore = 0;
			MJLog.LogError("无法获取到活动配置{0}", curSelectionID);
		}
		else
		{
			_totalScore = (int)AzurWorld.playerMgr.myPlayerData.GetActCurrencyNum(curSelectionID, data.ptCurrencyId);
		}
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	public void OnModuleEvent(UIEntity sender, EScenarioQuestPageEvent eve, BaseModuleEventArgs args = null)
	{
		if (args is CellScenarioQuestRewardEventArgs e && CanGetReward(e.id))
		{
			uint id = (uint)e.id;
			if (!_pendingRewardIds.Contains(id))
			{
				_pendingRewardIds.Add(id);
			}
			ScheduleRewardRequest();
		}
	}

	private void ScheduleRewardRequest()
	{
		if (!_isGettingReward && _pendingRewardIds.Count != 0)
		{
			if (_timerId >= 0)
			{
				TimerMgr.instance.Stop(_timerId);
			}
			_timerId = TimerMgr.instance.Once((float d) =>
			{
				_timerId = -1;
				RequestPendingRewards();
			}, RewardPopupDelay);
		}
	}

	private void RequestPendingRewards()
	{
		if (_isGettingReward || _pendingRewardIds.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (uint pendingRewardId in _pendingRewardIds)
		{
			if (CanGetReward((int)pendingRewardId))
			{
				list.Add(pendingRewardId);
			}
		}
		_pendingRewardIds.Clear();
		if (list.Count != 0)
		{
			_isGettingReward = true;
			uint[] rewards = list.ToArray();
			AzurWorld.scenarioManager.Requester.ActivityRewardGet(rewards, (int errorCode, object data) =>
			{
				OnRewardGetResult(errorCode, data);
			});
		}
	}

	private void OnRewardGetResult(int errorCode, object data)
	{
		_isGettingReward = false;
		if (errorCode != 0)
		{
			ScheduleRewardRequest();
		}
		else if (m_moduleScenarioQuestReward.Value != null)
		{
			DataUtil.OnHandleShowRewardWithShowType(errorCode, data, 3);
			RefreshData();
			RefreshScoreData();
			m_moduleScenarioQuestReward.Value.SetData(_totalScore, _rewardInfo);
			ScheduleRewardRequest();
		}
	}

	private bool CanGetReward(int rewardId)
	{
		if (rewardId <= 0)
		{
			return false;
		}
		foreach (Dictionary<int, RewardInfo> value2 in _rewardInfo.Values)
		{
			if (value2.TryGetValue(rewardId, out var value))
			{
				return value.state == ActivityRewardState.ArsFinish;
			}
		}
		return false;
	}
}
