using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectLevelGroupTabUIController : UIControllerBase
{
	private enum EIndex
	{
		All,
		Start
	}

	[AutoBind("./ScrollToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./ScrollToggleGroup/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	public Action<UnchartedGroupInfo> actionOnSelectGroup;

	private UIToggleGroup m_toggleGroup = new UIToggleGroup();

	private List<UnchartedGroupInfo> m_groupInfoList = new List<UnchartedGroupInfo>();

	private List<TeamSelectLevelGroupTabItemUIController> m_groupCtrlList = new List<TeamSelectLevelGroupTabItemUIController>();

	private UnchartedGroupInfo m_selectedGroupInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Init(OnItemInit);
		m_toggleGroup.actionOnSelectionChanged = OnSelectionChanged;
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		TeamSelectLevelGroupTabItemUIController p2 = GameObjectUtility.AddControllerToGameObject<TeamSelectLevelGroupTabItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	private void OnSelectionChanged(int p1)
	{
		m_selectedGroupInfo = null;
		if (p1 != 0)
		{
			m_selectedGroupInfo = m_groupInfoList.GetValueSafely(p1 - 1);
		}
		if (actionOnSelectGroup != null)
		{
			actionOnSelectGroup(m_selectedGroupInfo);
		}
	}

	public void UpdateView(UnchartedGroupInfo p1)
	{
		CollectGroupInfo();
		m_itemPool.ReleaseAll();
		m_groupCtrlList.Clear();
		TeamSelectLevelGroupTabItemUIController teamSelectLevelGroupTabItemUIController = m_itemPool.FetchComponent<TeamSelectLevelGroupTabItemUIController>();
		teamSelectLevelGroupTabItemUIController.UpdateView(ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_All));
		m_groupCtrlList.Add(teamSelectLevelGroupTabItemUIController);
		for (int i = 0; i < m_groupInfoList.Count; i++)
		{
			UnchartedGroupInfo unchartedGroupInfo = m_groupInfoList.get_Item(i);
			teamSelectLevelGroupTabItemUIController = m_itemPool.FetchComponent<TeamSelectLevelGroupTabItemUIController>();
			teamSelectLevelGroupTabItemUIController.UpdateView(unchartedGroupInfo.name);
			teamSelectLevelGroupTabItemUIController.SetLocked(!unchartedGroupInfo.isOpened);
			m_groupCtrlList.Add(teamSelectLevelGroupTabItemUIController);
		}
		m_toggleGroup.UpdateToggleList(m_groupCtrlList);
		if (p1 != null)
		{
			m_toggleGroup.Select(1 + m_groupInfoList.IndexOf(p1), p2: true);
		}
		else
		{
			m_toggleGroup.Select(0, p2: true);
		}
	}

	public void FocusSelected()
	{
		int p = ((m_selectedGroupInfo != null) ? (1 + m_groupInfoList.IndexOf(m_selectedGroupInfo)) : 0);
		UIUtility.SetNormalizeOfScrollIndex(m_scrollRect, p, 1 + m_groupInfoList.Count);
	}

	private void CollectGroupInfo()
	{
		m_groupInfoList.Clear();
		Singleton<UnchartedManager>.Instance.UpdateAllState();
		foreach (KeyValuePair<int, List<UnchartedGroupInfo>> item in Singleton<UnchartedManager>.Instance.GetGroupMapEnumerator())
		{
			foreach (UnchartedGroupInfo item2 in item.Value)
			{
				if (item2.isOpened && item2.canTeamWork)
				{
					m_groupInfoList.Add(item2);
				}
			}
		}
	}
}
