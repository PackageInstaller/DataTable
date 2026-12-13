using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/TeamExpGroup/LevelTitleText/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Detail/TeamExpGroup/ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_expFillImage;

	[AutoBind("./Detail/MoneyGroup/MoneyValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_moneyText;

	[AutoBind("./Detail/TeamExpGroup/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_expText;

	[AutoBind("./Detail/InfoPanel/SecondaryEnemy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyRoot;

	[AutoBind("./Detail/InfoPanel/MainEnemy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossRoot;

	public Action actionOnCloseStateEnded;

	private bool m_canClickBtn;

	private ArrestWarrantBossUIController m_bossCtrl;

	private ArrestWarrantEnemyListUIController m_enemyListCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_bossCtrl = GameObjectUtility.AddControllerToGameObject<ArrestWarrantBossUIController>(m_bossRoot);
		m_enemyListCtrl = GameObjectUtility.AddControllerToGameObject<ArrestWarrantEnemyListUIController>(m_enemyRoot);
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		m_expText.text = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, projectUPlayerContext.GamePlayer._0024VdD(), projectUPlayerContext.GamePlayer._0024WdD(), _1.prePlayerLevel, _1.prePlayerExp).ToString();
		m_levelText.text = projectUPlayerContext.GamePlayer._0024VdD().ToString();
		m_moneyText.text = _1.secretInfo.Gold.ToString();
		int levelMaxExp = GetLevelMaxExp(projectUPlayerContext.GamePlayer._0024VdD());
		m_expFillImage.fillAmount = ((levelMaxExp > 0) ? ((float)projectUPlayerContext.GamePlayer._0024WdD() / (float)levelMaxExp) : 1f);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, OnShowStateEnded);
		m_bossCtrl.SetInfo(_1.bossInfoList);
		m_enemyListCtrl.SetInfo(_1.enemyInfoList);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Combat_Victory_0");
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClickBtn)
		{
			m_canClickBtn = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, OnCloseStateEnded);
		}
	}

	private void OnShowStateEnded(bool _1)
	{
		m_canClickBtn = true;
	}

	private void OnCloseStateEnded(bool _1)
	{
		if (actionOnCloseStateEnded != null)
		{
			actionOnCloseStateEnded();
		}
	}

	private int GetLevelMaxExp(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1)?.Exp ?? 0;
	}
}
