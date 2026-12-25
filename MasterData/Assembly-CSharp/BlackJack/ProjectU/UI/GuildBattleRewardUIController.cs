using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRewardUIController : UIControllerBase
{
	private bool m_isShowTab;

	private GuildBattleScoreRankingUIController m_scoreRankPanelCtrl;

	private GuildBattleRankingRewardUIController m_rankRewardPanelUICtrl;

	private GuildBattleGradeRewardUIController m_gradeRewardUICtrl;

	private List<ToggleEx> m_toggleList = new List<ToggleEx>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/ToggleLightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateCtrl;

	[AutoBind("./Detail/Panels", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/ToggleLightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabRoot;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/Panels/PointRewardPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreRankPanelObj;

	[AutoBind("./Detail/Panels/Prefabs/PointRewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreRankItemObj;

	[AutoBind("./Detail/Panels/RankRewardPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankRewardPanelObj;

	[AutoBind("./Detail/Panels/Prefabs/RankRewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankRewardItemObj;

	[AutoBind("./Detail/Panels/LevelPreviewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeRewardPanelObj;

	[AutoBind("./Detail/Panels/Prefabs/LevelPreviewItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeRewardItemObj;

	[AutoBind("./Detail/Panels/Prefabs", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	public event Action EventOnApplyButtonClick;

	public event Action<GuildBattleGrade, int> EventOnGradeRewardBoxButtonClick;

	public event Action<int> EventOnTabClick;

	public event Action<UserSummary> EventOnShowPlayerSummaryButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scoreRankPanelCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleScoreRankingUIController>(m_scoreRankPanelObj);
		m_rankRewardPanelUICtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleRankingRewardUIController>(m_rankRewardPanelObj);
		m_gradeRewardUICtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleGradeRewardUIController>(m_gradeRewardPanelObj);
		m_scoreRankPanelCtrl.InitItemPool(m_scoreRankItemObj);
		m_rankRewardPanelUICtrl.InitItemPool(m_rankRewardItemObj);
		m_gradeRewardUICtrl.InitItemPool(m_gradeRewardItemObj);
		m_prefabRoot.SetActiveSafely(p2: false);
		m_scoreRankPanelCtrl.SetButtonClickListener("m_applyButton", OnApplyButtonClick);
		m_scoreRankPanelCtrl.EventOnShowPlayerSummaryButtonClick += OnPlayerSimpleInfoButtonClick;
		m_gradeRewardUICtrl.EventOnRewardBoxClick += OnGradeRewardBoxButtonClick;
		List<GameObject> list = new List<GameObject>(m_tabRoot.GetChildren());
		for (int i = 0; i < list.Count; i++)
		{
			GameObjectUtility.AddControllerToGameObject<GuildBattleSimpleTabUIController>(list.get_Item(i)).Init(i, OnTabClick);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, bool p2 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, (!p1) ? "Close" : (p2 ? "ShowNormal" : "ShowLevelReward")));
	}

	public void UpdateToggle(bool p1, int p2)
	{
		m_isShowTab = p1;
		if (p1)
		{
			m_tabStateCtrl.SetToUIStateExtra(p2.ToString(), p2: false, p3: false);
		}
		m_panelStateCtrl.SetToUIStateExtra(p2.ToString(), p2: false, p3: false);
	}

	public void UpdatePanel(GuildBattleGrade p1, bool p2, List<GuildBattleEntityGroupInfo.EntitySummary> p3)
	{
		if (p2)
		{
			m_scoreRankPanelCtrl.UpdatePanel(p3);
			m_rankRewardPanelUICtrl.UpdatePanel(p1);
		}
		m_gradeRewardUICtrl.UpdatePanel();
	}

	private void OnTabClick(int p1)
	{
		if (EventOnTabClick != null)
		{
			EventOnTabClick(p1);
		}
		else
		{
			UpdateToggle(m_isShowTab, p1);
		}
	}

	private void OnApplyButtonClick(UIControllerBase p1)
	{
		if (EventOnApplyButtonClick != null)
		{
			EventOnApplyButtonClick();
		}
	}

	private void OnGradeRewardBoxButtonClick(GuildBattleGrade p1, int p2)
	{
		if (EventOnGradeRewardBoxButtonClick != null)
		{
			EventOnGradeRewardBoxButtonClick(p1, p2);
		}
	}

	private void OnPlayerSimpleInfoButtonClick(UserSummary p1)
	{
		if (EventOnShowPlayerSummaryButtonClick != null)
		{
			EventOnShowPlayerSummaryButtonClick(p1);
		}
	}
}
