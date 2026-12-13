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
		m_prefabRoot.SetActiveSafely(_1: false);
		m_scoreRankPanelCtrl.SetButtonClickListener("m_applyButton", OnApplyButtonClick);
		m_scoreRankPanelCtrl.EventOnShowPlayerSummaryButtonClick += OnPlayerSimpleInfoButtonClick;
		m_gradeRewardUICtrl.EventOnRewardBoxClick += OnGradeRewardBoxButtonClick;
		List<GameObject> list = new List<GameObject>(m_tabRoot.GetChildren());
		for (int i = 0; i < list.Count; i++)
		{
			GameObjectUtility.AddControllerToGameObject<GuildBattleSimpleTabUIController>(list.get_Item(i)).Init(i, OnTabClick);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, (!_1) ? "Close" : (_1 ? "ShowNormal" : "ShowLevelReward")));
	}

	public void UpdateToggle(bool _1, int _1)
	{
		m_isShowTab = _1;
		if (_1)
		{
			m_tabStateCtrl.SetToUIStateExtra(_1.ToString(), false, false);
		}
		m_panelStateCtrl.SetToUIStateExtra(_1.ToString(), false, false);
	}

	public void UpdatePanel(GuildBattleGrade _1, bool _1, List<GuildBattleEntityGroupInfo.EntitySummary> _1)
	{
		if (_1)
		{
			m_scoreRankPanelCtrl.UpdatePanel(_1);
			m_rankRewardPanelUICtrl.UpdatePanel(_1);
		}
		m_gradeRewardUICtrl.UpdatePanel();
	}

	private void OnTabClick(int _1)
	{
		if (EventOnTabClick != null)
		{
			EventOnTabClick(_1);
		}
		else
		{
			UpdateToggle(m_isShowTab, _1);
		}
	}

	private void OnApplyButtonClick(UIControllerBase _1)
	{
		if (EventOnApplyButtonClick != null)
		{
			EventOnApplyButtonClick();
		}
	}

	private void OnGradeRewardBoxButtonClick(GuildBattleGrade _1, int _1)
	{
		if (EventOnGradeRewardBoxButtonClick != null)
		{
			EventOnGradeRewardBoxButtonClick(_1, _1);
		}
	}

	private void OnPlayerSimpleInfoButtonClick(UserSummary _1)
	{
		if (EventOnShowPlayerSummaryButtonClick != null)
		{
			EventOnShowPlayerSummaryButtonClick(_1);
		}
	}
}
