using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Detail2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelGroupTabRoot;

	[AutoBind("./Detail/Detail1/SwitchState/LevelTab", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelTabRoot;

	[AutoBind("./Detail/Detail1/SwitchState/TeamList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_teamListRoot;

	[AutoBind("./Detail/Detail1/CreateTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_createTeamBtn;

	[AutoBind("./Detail/Detail1/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_autoBtnObj;

	[AutoBind("./Detail/Detail1/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_refreshListBtn;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/Detail1/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchStateCtrl;

	public Action actionOnReturnBtnClicked;

	public Action actionOnRefreshListBtnClicked;

	public Action actionOnCreateTeamBtnClicked;

	public Action<TeamSelectAutoButtonUIController.EState, UnchartedGroupInfo, UnchartedGroupItemInfo> actionOnAutoBtnClicked;

	public Action<TeamSelectTeamContext> actionOnTeamJoinBtnClicked;

	public Action<UnchartedGroupInfo, UnchartedGroupItemInfo> actionOnSelectedItemChanged;

	private TeamSelectLevelGroupTabUIController m_levelGroupTabCtrl;

	private TeamSelectLevelTabUIController m_levelTabCtrl;

	private TeamSelectTeamListUIController m_teamListCtrl;

	private TeamSelectAutoButtonUIController m_autoBtn;

	private List<TeamSelectTeamContext> m_teamContextList;

	private UnchartedGroupInfo m_selectedGroupInfo;

	private UnchartedGroupItemInfo m_selectedGroupItemInfo;

	private bool m_isLargeTeamList;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelGroupTabCtrl = GameObjectUtility.AddControllerToGameObject<TeamSelectLevelGroupTabUIController>(m_levelGroupTabRoot);
		m_levelTabCtrl = GameObjectUtility.AddControllerToGameObject<TeamSelectLevelTabUIController>(m_levelTabRoot);
		m_teamListCtrl = GameObjectUtility.AddControllerToGameObject<TeamSelectTeamListUIController>(m_teamListRoot);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_levelGroupTabCtrl.actionOnSelectGroup = OnSelectGroup;
		m_levelTabCtrl.actionOnSelectGroupItem = OnSelectGroupItem;
		m_teamListCtrl.actionOnTeamJoinBtnClicked = OnTeamJoinBtnClicked;
		m_refreshListBtn.onClick.AddListener(OnRefreshListBtnClicked);
		m_createTeamBtn.onClick.AddListener(OnCreateTeamBtnClicked);
		m_autoBtn = GameObjectUtility.AddControllerToGameObject<TeamSelectAutoButtonUIController>(m_autoBtnObj);
		m_autoBtn.actionOnClicked = OnAutoBtnClicked;
	}

	public void UpdateView(UnchartedGroupInfo p1)
	{
		m_teamListCtrl.UpdateView(null, p2: true);
		m_teamListCtrl.ResetPos();
		m_levelGroupTabCtrl.UpdateView(p1);
		m_levelGroupTabCtrl.FocusSelected();
	}

	public void UpdateView(List<TeamSelectTeamContext> p1)
	{
		m_teamContextList = p1;
		m_teamListCtrl.UpdateView(m_teamContextList, m_isLargeTeamList);
		m_teamListCtrl.ResetPos();
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayCloseAnim(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void FocusSelected()
	{
		m_levelGroupTabCtrl.FocusSelected();
	}

	public void SetAutoBtnState(TeamSelectAutoButtonUIController.EState p1)
	{
		m_autoBtn.SetState(p1);
	}

	public void SetSearchState(bool p1)
	{
		m_teamListCtrl.SetSearch(p1);
	}

	private void OnSelectGroup(UnchartedGroupInfo p1)
	{
		m_selectedGroupInfo = p1;
		m_isLargeTeamList = p1 == null || p1.itemInfoList.Count <= 1;
		m_switchStateCtrl.SetToUIStateExtra(m_isLargeTeamList ? "Large" : "Small", p2: false, p3: false);
		m_levelTabCtrl.UpdateView(p1);
		m_levelTabCtrl.FocusSelected();
	}

	private void OnSelectGroupItem(UnchartedGroupItemInfo p1)
	{
		m_selectedGroupItemInfo = p1;
		m_autoBtn.SetActiveSafely(m_selectedGroupItemInfo != null);
		if (actionOnSelectedItemChanged != null)
		{
			actionOnSelectedItemChanged(m_selectedGroupInfo, p1);
		}
	}

	private void OnTeamJoinBtnClicked(TeamSelectTeamContext p1)
	{
		if (actionOnTeamJoinBtnClicked != null)
		{
			actionOnTeamJoinBtnClicked(p1);
		}
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnRefreshListBtnClicked()
	{
		if (actionOnRefreshListBtnClicked != null)
		{
			actionOnRefreshListBtnClicked();
		}
	}

	private void OnCreateTeamBtnClicked()
	{
		if (actionOnCreateTeamBtnClicked != null)
		{
			actionOnCreateTeamBtnClicked();
		}
	}

	private void OnAutoBtnClicked(TeamSelectAutoButtonUIController.EState p1)
	{
		if (actionOnAutoBtnClicked != null)
		{
			actionOnAutoBtnClicked(p1, m_selectedGroupInfo, m_selectedGroupItemInfo);
		}
	}
}
