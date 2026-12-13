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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1)
	{
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = GameStaticVar.gamePlayer._0024xfD();
		m_jackportText.SetTextSafely(botGameSeasonRedisInfo?.TotalBotPoints ?? 0);
	}

	public void UpdateBringWealthRank(RankingListInfo _1, Dictionary<string, int> _1)
	{
		m_tabStateCtrl.SetToUIStateExtra("1", false, false);
		m_bringWealthTabButton.SetIsOn(_1: true);
		m_spendWealthTabButton.SetIsOn(_1: false);
		m_bringWealthRankCtrl.UpdatePanel(_1, _1);
	}

	public void UpdateSpendWealthRank(RankingListInfo _1)
	{
		m_tabStateCtrl.SetToUIStateExtra("2", false, false);
		m_bringWealthTabButton.SetIsOn(_1: false);
		m_spendWealthTabButton.SetIsOn(_1: true);
		BotGameSeasonStage botGameSeasonStage = GameStaticVar.gamePlayer._0024wfD()._0024Rfb(GameStaticVar.gamePlayer._0024Jpd());
		m_spendWealthRankCtrl.UpdatePanel(_1, botGameSeasonStage >= BotGameSeasonStage.RewardStage);
	}

	protected void OnUIItemStrongCharBtnClick(UserSummary _1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(_1);
		}
	}
}
