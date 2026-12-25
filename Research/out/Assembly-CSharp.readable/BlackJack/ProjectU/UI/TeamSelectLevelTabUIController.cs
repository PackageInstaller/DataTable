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

public class TeamSelectLevelTabUIController : UIControllerBase
{
	private enum EIndex
	{
		All,
		Start
	}

	[AutoBind("./Scroll", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Scroll/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	public Action<UnchartedGroupItemInfo> actionOnSelectGroupItem;

	private UIToggleGroup m_toggleGroup = new UIToggleGroup();

	private List<UnchartedGroupItemInfo> m_itemInfoList = new List<UnchartedGroupItemInfo>();

	private List<TeamSelectLevelTabItemUIController> m_itemCtrlList = new List<TeamSelectLevelTabItemUIController>();

	private UnchartedGroupItemInfo m_selectedGroupItemInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Init(OnItemInit);
		m_toggleGroup.autoRefresh = false;
		m_toggleGroup.actionOnSelectionChanged = OnSelectionChanged;
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		TeamSelectLevelTabItemUIController p2 = GameObjectUtility.AddControllerToGameObject<TeamSelectLevelTabItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	private void OnSelectionChanged(int p1)
	{
		UnchartedGroupItemInfo unchartedGroupItemInfo = null;
		if (p1 != 0)
		{
			unchartedGroupItemInfo = m_itemInfoList.GetValueSafely(p1 - 1);
		}
		if (unchartedGroupItemInfo == null || (unchartedGroupItemInfo.isOpened && unchartedGroupItemInfo.isUnlocked))
		{
			m_toggleGroup.Refresh();
			if (actionOnSelectGroupItem != null)
			{
				actionOnSelectGroupItem(unchartedGroupItemInfo);
			}
		}
	}

	public void UpdateView(UnchartedGroupInfo p1)
	{
		CollectGroupInfo(p1);
		m_itemPool.ReleaseAll();
		m_itemCtrlList.Clear();
		TeamSelectLevelTabItemUIController teamSelectLevelTabItemUIController = m_itemPool.FetchComponent<TeamSelectLevelTabItemUIController>();
		teamSelectLevelTabItemUIController.UpdateView(ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_All), p2: false, p3: false);
		m_itemCtrlList.Add(teamSelectLevelTabItemUIController);
		for (int i = 0; i < m_itemInfoList.Count; i++)
		{
			UnchartedGroupItemInfo unchartedGroupItemInfo = m_itemInfoList.get_Item(i);
			if (unchartedGroupItemInfo.isOpened)
			{
				teamSelectLevelTabItemUIController = m_itemPool.FetchComponent<TeamSelectLevelTabItemUIController>();
				teamSelectLevelTabItemUIController.UpdateView(unchartedGroupItemInfo.level.ToString(), p2: true, !unchartedGroupItemInfo.isUnlocked);
				m_itemCtrlList.Add(teamSelectLevelTabItemUIController);
			}
		}
		m_toggleGroup.UpdateToggleList(m_itemCtrlList);
		m_toggleGroup.Select(0, p2: true);
	}

	public void FocusSelected()
	{
		int p = ((m_selectedGroupItemInfo != null) ? (1 + m_itemInfoList.IndexOf(m_selectedGroupItemInfo)) : 0);
		UIUtility.SetNormalizeOfScrollIndex(m_scrollRect, p, 1 + m_itemInfoList.Count);
	}

	private void CollectGroupInfo(UnchartedGroupInfo p1)
	{
		m_itemInfoList.Clear();
		if (p1 != null)
		{
			p1.UpdateState();
			m_itemInfoList.AddRange(p1.itemInfoList);
		}
	}
}
