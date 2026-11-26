using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioQuestReward : UIModule, IModuleEventSystem<EScenarioQuestPageEvent>, IUISystem
{
	public enum EScenarioRewardViewState
	{
		Normal,
		Other
	}

	protected const string TXT_SCORE_VALUE = "txtScoreValue";

	protected const string GRID_VIEW_REWARDS_INFO = "gridViewRewardsInfo";

	protected const string LIST_TAB = "list_Tab";

	protected const string GRID_VIEW_REWARDS_INFO_FOCUS_INDEX = "gridViewRewardsInfoFocusIndex";

	protected const string TAB_ID = "tab_id";

	protected const string TAB_ON_SELECT = "tab_onSelect";

	protected const string GO_SCORE = "go_Score";

	protected const string TXT_SCORE_TITLE = "txt_score_title";

	protected LTextMeshProUGUIBinderWrap<string> m_txtScoreValue;

	protected LGridViewBinderModuleWrap<CellScenarioQuestRewardInfo> m_gridViewRewardsInfo;

	protected LListBinderModuleWrap<CellScenarioQuestRewardTab> m_listTab;

	protected LTabGroupBinderWrapInt m_tabId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabOnSelect;

	protected GameObjectBinderWrapBool m_goScore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScoreTitle;

	private List<int> m_tabs;

	private Dictionary<int, Dictionary<int, PageScenarioQuestReward.RewardInfo>> m_rewards;

	private Dictionary<int, List<PageScenarioQuestReward.RewardInfo>> _sortedRewards = new Dictionary<int, List<PageScenarioQuestReward.RewardInfo>>();

	private int m_activityType;

	private EScenarioRewardViewState _curViewState;

	protected int activityType
	{
		get
		{
			return m_activityType;
		}
		set
		{
			if (m_activityType != value)
			{
				m_activityType = value;
				m_gridViewRewardsInfo.Count = _sortedRewards.get_Item(value).Count;
			}
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtScoreValue = new LTextMeshProUGUIBinderWrap<string>("txtScoreValue", bind);
		m_gridViewRewardsInfo = new LGridViewBinderModuleWrap<CellScenarioQuestRewardInfo>("gridViewRewardsInfo", bind, this);
		m_listTab = new LListBinderModuleWrap<CellScenarioQuestRewardTab>("list_Tab", bind, this);
		m_tabId = new LTabGroupBinderWrapInt("tab_id", bind);
		m_tabOnSelect = new LTabGroupBinderWrap<UnityAction<int>>("tab_onSelect", bind);
		m_goScore = new GameObjectBinderWrapBool("go_Score", bind);
		m_txtScoreTitle = new LTextMeshProUGUIBinderWrap<string>("txt_score_title", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridViewRewardsInfo.Dispose();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_gridViewRewardsInfo.SetOnAddAction(SetAddRewardCell);
		m_listTab.SetOnAddAction(SetAddTabCell);
		m_tabOnSelect.Add = OnToggle;
		m_activityType = -1;
		OnViewStateChange();
		int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(curSelectionID);
		if (data == null)
		{
			MJLog.LogError("无法获取到活动配置{0}", curSelectionID);
			return;
		}
		int ptCurrencyId = data.ptCurrencyId;
		TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(ptCurrencyId);
		if (data2 == null || data2.name == null)
		{
			MJLog.LogError("无法获取到货币配置{0}", ptCurrencyId);
		}
		else
		{
			m_txtScoreTitle.Value = string.Format(TDWordsTable.Get("ui_item_limit"), data2.name.value);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public void SetData(int totalScore, Dictionary<int, Dictionary<int, PageScenarioQuestReward.RewardInfo>> rewardInfo)
	{
		SetScoreInfo(totalScore);
		SetRewardData(rewardInfo);
	}

	private void SetScoreInfo(int count)
	{
		int ptCurrencyMax = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(AzurWorld.scenarioManager.GlobalData.CurSelectionID).ptCurrencyMax;
		if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60001)
		{
			m_txtScoreValue.Value = string.Format($"<color=#bb5877><size=52>{count}</size></color>/{ptCurrencyMax}");
		}
		else
		{
			m_txtScoreValue.Value = string.Format($"<color=#FFFFFF><size=52>{count}</size></color>/{ptCurrencyMax}");
		}
	}

	private void SetRewardData(Dictionary<int, Dictionary<int, PageScenarioQuestReward.RewardInfo>> rewards)
	{
		if (rewards == null)
		{
			return;
		}
		m_rewards = rewards;
		foreach (KeyValuePair<int, Dictionary<int, PageScenarioQuestReward.RewardInfo>> reward in m_rewards)
		{
			if (!_sortedRewards.ContainsKey(reward.Key))
			{
				_sortedRewards.set_Item(reward.Key, new List<PageScenarioQuestReward.RewardInfo>());
			}
			_sortedRewards.set_Item(reward.Key, reward.Value.Values.ToList());
		}
		foreach (KeyValuePair<int, List<PageScenarioQuestReward.RewardInfo>> sortedReward in _sortedRewards)
		{
			sortedReward.Value.Sort((PageScenarioQuestReward.RewardInfo x, PageScenarioQuestReward.RewardInfo y) =>
			{
				int num2 = ((x.state != ActivityRewardState.ArsFinish) ? ((x.state == ActivityRewardState.ArsNone) ? 1 : 2) : 0);
				int value = ((y.state != ActivityRewardState.ArsFinish) ? ((y.state == ActivityRewardState.ArsNone) ? 1 : 2) : 0);
				return num2.CompareTo(value);
			});
		}
		List<int> list = rewards.Keys.ToList();
		bool num = m_tabs == null || !m_tabs.SequenceEqual(list);
		m_tabs = list;
		if (num)
		{
			m_listTab.Count = 0;
			m_listTab.Count = m_tabs.Count;
		}
		if (activityType == -1)
		{
			activityType = m_tabs.First();
			m_tabId.Value = m_tabs.First();
		}
		else
		{
			m_gridViewRewardsInfo.Count = _sortedRewards.get_Item(m_activityType).Count;
		}
	}

	private void OnViewStateChange()
	{
	}

	private void OnToggle(EScenarioEvent events, VarList varList)
	{
		activityType = varList.GetInt(0);
	}

	private void OnToggle(int arg0)
	{
		activityType = arg0;
		m_goScore.Value = activityType == AzurWorld.scenarioManager.GlobalData.EventsRewardGroupPT;
	}

	private void SetAddTabCell(GameObject go, int index, bool isReload, CellScenarioQuestRewardTab cell)
	{
		if (m_tabs != null && index >= 0 && index < m_tabs.Count)
		{
			cell.SetData(m_tabs.get_Item(index), isReload);
		}
	}

	private void SetAddRewardCell(GameObject go, int index, bool isReload, CellScenarioQuestRewardInfo cell)
	{
		if (_sortedRewards != null && _sortedRewards.ContainsKey(activityType) && index >= 0 && index < _sortedRewards.get_Item(activityType).Count)
		{
			cell.SetData(_sortedRewards.get_Item(activityType).get_Item(index));
		}
	}

	public void OnDataRefresh()
	{
		foreach (CellScenarioQuestRewardInfo item in m_gridViewRewardsInfo.ModuleTable)
		{
			item.OnDataRefresh();
		}
	}

	public void OnModuleEvent(UIEntity sender, EScenarioQuestPageEvent eve, BaseModuleEventArgs args = null)
	{
		if (args is CellScenarioQuestRewardEventArgs { id: var id })
		{
			CellScenarioQuestRewardEventArgs e2 = ClassManager.Get<CellScenarioQuestRewardEventArgs>();
			e2.id = id;
			Emit(EScenarioQuestPageEvent.OnCellClick, (BaseModuleEventArgs)e2);
		}
	}
}
