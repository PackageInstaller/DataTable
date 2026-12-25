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

	public void UpdateView(BattleResultDataCollection p1)
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		m_expText.text = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Player, projectUPlayerContext.GamePlayer._0024wjD(), projectUPlayerContext.GamePlayer._0024xjD(), p1.prePlayerLevel, p1.prePlayerExp).ToString();
		m_levelText.text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
		m_moneyText.text = p1.secretInfo.Gold.ToString();
		int levelMaxExp = GetLevelMaxExp(projectUPlayerContext.GamePlayer._0024wjD());
		m_expFillImage.fillAmount = ((levelMaxExp > 0) ? ((float)projectUPlayerContext.GamePlayer._0024xjD() / (float)levelMaxExp) : 1f);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, OnShowStateEnded);
		m_bossCtrl.SetInfo(p1.bossInfoList);
		m_enemyListCtrl.SetInfo(p1.enemyInfoList);
		AudioPlayUtility.PlayBackGroundMusic("BGM_Combat_Victory_0");
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClickBtn)
		{
			m_canClickBtn = false;
			m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, OnCloseStateEnded);
		}
	}

	private void OnShowStateEnded(bool p1)
	{
		m_canClickBtn = true;
	}

	private void OnCloseStateEnded(bool p1)
	{
		if (actionOnCloseStateEnded != null)
		{
			actionOnCloseStateEnded();
		}
	}

	private int GetLevelMaxExp(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(p1)?.Exp ?? 0;
	}
}
