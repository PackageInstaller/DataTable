using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetRankUIController : UIControllerBase
{
	private BotGameBringWealthRankUIController m_bringWealthRankCtrl;

	private BotGameSpendWealthRankUIController m_spendWealthRankCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Down", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateCtrl;

	[AutoBind("./Detail/Up/Title/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jackportText;

	[AutoBind("./Detail/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_bringWealthTabButton;

	[AutoBind("./Detail/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_spendWealthTabButton;

	[AutoBind("./Detail/Down", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankRoot;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public event Action<UserSummary> EventOnPlayerStrongCharClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bringWealthRankCtrl = GameObjectUtility.AddControllerToGameObject<BotGameBringWealthRankUIController>(m_rankRoot);
		m_bringWealthRankCtrl.EventOnPlayerStrongCharClick += OnUIItemStrongCharBtnClick;
		m_spendWealthRankCtrl = GameObjectUtility.AddControllerToGameObject<BotGameSpendWealthRankUIController>(m_rankRoot);
		m_spendWealthRankCtrl.EventOnPlayerStrongCharClick += OnUIItemStrongCharBtnClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = GameStaticVar.gamePlayer._0024XlD();
		m_jackportText.SetTextSafely(botGameSeasonRedisInfo?.TotalBotPoints ?? 0);
	}

	public void UpdateBringWealthRank(RankingListInfo p1, Dictionary<string, int> p2)
	{
		m_tabStateCtrl.SetToUIStateExtra("1", p2: false, p3: false);
		m_bringWealthTabButton.SetIsOn(p1: true);
		m_spendWealthTabButton.SetIsOn(p1: false);
		m_bringWealthRankCtrl.UpdatePanel(p1, p2);
	}

	public void UpdateSpendWealthRank(RankingListInfo p1)
	{
		m_tabStateCtrl.SetToUIStateExtra("2", p2: false, p3: false);
		m_bringWealthTabButton.SetIsOn(p1: false);
		m_spendWealthTabButton.SetIsOn(p1: true);
		BotGameSeasonStage botGameSeasonStage = GameStaticVar.gamePlayer._0024WlD()._0024zFb(GameStaticVar.gamePlayer._0024PUd());
		m_spendWealthRankCtrl.UpdatePanel(p1, botGameSeasonStage >= BotGameSeasonStage.RewardStage);
	}

	protected void OnUIItemStrongCharBtnClick(UserSummary p1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(p1);
		}
	}
}
