using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaUIController_V2 : UIControllerBase
{
	private float m_refreshTimer;

	private UnRealSeaCatalogueUICtrl_V2 m_CatalogueUICtrl;

	private PlayerCurrencyUIController m_currencyCtrl;

	public UnRealSeaManualUITask_V2 m_belongtask;

	private UnrealSeaBossChallengeButtonUIController m_bossChallengeButtonCtrl;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogue;

	[AutoBind("./Detail/RightCoverImage/BossBattleButton", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_bossChallengeButtonRoot;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBossChallengeButtonClick;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_goCurrency);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogueUICtrl_V2>(m_goCatalogue);
		m_CatalogueUICtrl.SetRootControl(this);
		m_bossChallengeButtonCtrl = null;
		if (m_bossChallengeButtonRoot != null)
		{
			m_bossChallengeButtonCtrl = GameObjectUtility.AddControllerToGameObject<UnrealSeaBossChallengeButtonUIController>(m_bossChallengeButtonRoot);
			m_bossChallengeButtonCtrl.Init();
			m_bossChallengeButtonCtrl.EventOnBossChallengeButtonClick += OnBossChallengeButtonClick;
		}
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
	}

	public void SetBelongUITask(UnRealSeaManualUITask_V2 p1)
	{
		m_belongtask = p1;
		m_currencyCtrl.m_belongTask = p1;
	}

	public void Show()
	{
		m_CatalogueUICtrl.Show();
		if (m_bossChallengeButtonCtrl != null)
		{
			m_bossChallengeButtonCtrl.UpdateButton(m_belongtask.m_Cfg.BossChallengeID);
		}
	}

	public void Refresh()
	{
		m_CatalogueUICtrl.UpdateState();
		if (m_bossChallengeButtonCtrl != null)
		{
			m_bossChallengeButtonCtrl.UpdateButton(m_belongtask.m_Cfg.BossChallengeID);
		}
	}

	public void Update()
	{
	}

	private void OnBossChallengeButtonClick()
	{
		if (EventOnBossChallengeButtonClick != null)
		{
			EventOnBossChallengeButtonClick();
		}
	}
}
