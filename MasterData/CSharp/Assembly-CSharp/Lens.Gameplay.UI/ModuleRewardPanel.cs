using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRewardPanel : UIModule
{
	private const string REWARD_DESC = "reward_desc";

	private const string NEXT_REWARDS = "nextRewards";

	private const string MAP_REWARD_LIST = "map_rewardList";

	private const string TIPS = "tips";

	private const string TITLE = "title";

	private LTextMeshProUGUIBinderWrap<string> m_rewardDesc;

	private UIBindingBinderWrap<cellExplorationRewards> m_nextRewards;

	private LTableViewBinderWrapTable m_mapRewardList;

	private LTextMeshProUGUIBinderWrap<string> m_tips;

	private LTextMeshProUGUIBinderWrap<string> m_title;

	private UnityAction<GameObject, int, bool, cellExplorationRewards> m_map_rewardList_cellExplorationRewards_action;

	private UnityAction<GameObject, int, bool, cellExplorationMilestone> m_map_rewardList_cellExplorationMilestone_action;

	private TableComponent<cellExplorationRewards> m_map_rewardListcellExplorationRewardsTable;

	private TableComponent<cellExplorationMilestone> m_map_rewardListcellExplorationMilestoneTable;

	private readonly List<ExplorationRewardCellData> m_rewardItems = new List<ExplorationRewardCellData>();

	private ExplorationRewardPageData m_data;

	private int m_defaultStageIndex;

	private int m_currentNextRewardIndex = -2;

	private void AddmapRewardListAction(GameObject go, int index, bool isAn, string type)
	{
		if (!(type == "cellExplorationRewards"))
		{
			if (type == "cellExplorationMilestone")
			{
				cellExplorationMilestone arg = m_map_rewardListcellExplorationMilestoneTable.Spawn(go);
				m_map_rewardList_cellExplorationMilestone_action?.Invoke(go, index, isAn, arg);
			}
		}
		else
		{
			cellExplorationRewards arg2 = m_map_rewardListcellExplorationRewardsTable.Spawn(go);
			m_map_rewardList_cellExplorationRewards_action?.Invoke(go, index, isAn, arg2);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardDesc = new LTextMeshProUGUIBinderWrap<string>("reward_desc", bind);
		m_nextRewards = new UIBindingBinderWrap<cellExplorationRewards>("nextRewards", bind, this);
		m_mapRewardList = new LTableViewBinderWrapTable("map_rewardList", bind);
		m_tips = new LTextMeshProUGUIBinderWrap<string>("tips", bind);
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_map_rewardListcellExplorationRewardsTable = AddComponent<TableComponent<cellExplorationRewards>>();
		m_map_rewardListcellExplorationMilestoneTable = AddComponent<TableComponent<cellExplorationMilestone>>();
		m_mapRewardList.SetOnAddAction(AddmapRewardListAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_nextRewards.Dispose();
		m_mapRewardList.Dispose();
	}

	public override void Created()
	{
		m_map_rewardList_cellExplorationRewards_action = OnAddRewardCell;
		m_map_rewardList_cellExplorationMilestone_action = OnAddMilestoneCell;
		m_mapRewardList.ReuseIdentifier(GetRewardCellIdentifier);
		SetDataContent(null);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_mapRewardList.Value != null)
		{
			LTableView value = m_mapRewardList.Value;
			value.rectOnEndDrag = (Action)Delegate.Remove(value.rectOnEndDrag, new Action(OnRewardListEndDrag));
			LTableView value2 = m_mapRewardList.Value;
			value2.rectOnEndDrag = (Action)Delegate.Combine(value2.rectOnEndDrag, new Action(OnRewardListEndDrag));
			m_mapRewardList.Value.onValueChanged.RemoveListener(OnRewardListValueChanged);
			m_mapRewardList.Value.onValueChanged.AddListener(OnRewardListValueChanged);
		}
	}

	public override void OnClose()
	{
		if (m_mapRewardList.Value != null)
		{
			LTableView value = m_mapRewardList.Value;
			value.rectOnEndDrag = (Action)Delegate.Remove(value.rectOnEndDrag, new Action(OnRewardListEndDrag));
			m_mapRewardList.Value.onValueChanged.RemoveListener(OnRewardListValueChanged);
		}
		base.OnClose();
	}

	public void SetDataContent(ExplorationRewardPageData data)
	{
		m_data = data;
		m_rewardItems.Clear();
		if (data != null)
		{
			m_rewardItems.AddRange(data.Rewards);
		}
		m_rewardDesc.Value = data?.PanelDesc ?? string.Empty;
		m_tips.Value = GetScanDescText(data);
		m_title.Value = data?.MapName ?? string.Empty;
		m_defaultStageIndex = GetDefaultStageIndex();
		m_currentNextRewardIndex = -2;
		RefreshNextReward(m_defaultStageIndex);
		m_mapRewardList.Count = m_rewardItems.Count;
	}

	private string GetRewardCellIdentifier(int index)
	{
		if (index < 0 || index >= m_rewardItems.Count)
		{
			return string.Empty;
		}
		if (!m_rewardItems.get_Item(index).IsMilestone)
		{
			return "cellExplorationRewards";
		}
		return "cellExplorationMilestone";
	}

	private void OnAddRewardCell(GameObject go, int index, bool isAnim, cellExplorationRewards cell)
	{
		if (cell != null && index >= 0 && index < m_rewardItems.Count)
		{
			cell.SetDataContent(m_rewardItems.get_Item(index), index, GetCurrentExploreLevel());
		}
	}

	private void OnAddMilestoneCell(GameObject go, int index, bool isAnim, cellExplorationMilestone cell)
	{
		if (cell != null && index >= 0 && index < m_rewardItems.Count)
		{
			cell.SetDataContent(m_rewardItems.get_Item(index), index, GetCurrentExploreLevel());
		}
	}

	private int GetDefaultStageIndex()
	{
		for (int i = 0; i < m_rewardItems.Count; i++)
		{
			ExplorationRewardCellData explorationRewardCellData = m_rewardItems.get_Item(i);
			if (explorationRewardCellData.Scan == 1 && m_data != null && explorationRewardCellData.Level > m_data.CurrentLevel)
			{
				return i;
			}
		}
		for (int j = 0; j < m_rewardItems.Count; j++)
		{
			if (m_rewardItems.get_Item(j).Scan == 1)
			{
				return j;
			}
		}
		return -1;
	}

	private void OnRewardListEndDrag()
	{
		RefreshNextRewardByScrollPosition();
	}

	private void OnRewardListValueChanged(Vector2 _)
	{
		RefreshNextRewardByScrollPosition();
	}

	private void RefreshNextRewardByScrollPosition()
	{
		if (!(m_mapRewardList.Value == null))
		{
			int snapIndex = m_mapRewardList.Value.GetSnapIndex(findFarthest: true);
			if (snapIndex > m_defaultStageIndex)
			{
				RefreshNextReward(GetNextStageIndex(snapIndex));
			}
			else
			{
				RefreshNextReward(m_defaultStageIndex);
			}
		}
	}

	private int GetNextStageIndex(int startIndex)
	{
		for (int i = Mathf.Max(0, startIndex); i < m_rewardItems.Count; i++)
		{
			if (m_rewardItems.get_Item(i).Scan == 1)
			{
				return i;
			}
		}
		return m_defaultStageIndex;
	}

	private void RefreshNextReward(int index)
	{
		if (m_currentNextRewardIndex != index)
		{
			m_currentNextRewardIndex = index;
			if (index < 0 || index >= m_rewardItems.Count)
			{
				m_nextRewards.Value.SetDataContent(null, -1);
			}
			else
			{
				m_nextRewards.Value.SetDataContent(m_rewardItems.get_Item(index), index, GetCurrentExploreLevel());
			}
		}
	}

	private int GetCurrentExploreLevel()
	{
		return m_data?.CurrentLevel ?? 0;
	}

	private static string GetScanDescText(ExplorationRewardPageData data)
	{
		if (data == null || string.IsNullOrEmpty(data.ScanDesc))
		{
			return string.Empty;
		}
		string arg = $"{data.ScanReceivedCount}/{data.ScanTotalCount}";
		return TDWordsTable.Get("ui_explore_reward_text_01", data.ScanDesc, arg);
	}
}
