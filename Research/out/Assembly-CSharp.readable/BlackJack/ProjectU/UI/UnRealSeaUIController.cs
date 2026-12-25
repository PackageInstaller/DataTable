using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaUIController : UIControllerBase
{
	private float m_refreshTimer;

	private UnRealSeaCatalogueUICtrl m_CatalogueUICtrl;

	private PlayerCurrencyUIController m_currencyCtrl;

	public UnRealSeaManualUITask m_belongtask;

	private UnRealSeaStarBonusUICtrl m_starCtrl;

	private UnrealSeaBossChallengeButtonUIController m_bossChallengeButtonCtrl;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./PlayerCurrency/SweepTicket", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_sweepTicketRoot;

	[AutoBind("./PlayerCurrency/SweepTicket/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtSweepTickets;

	[AutoBind("./PlayerCurrency/SweepTicket/ClickAreaButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnSweepTickect;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogue;

	[AutoBind("./BottomGorup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_goStarGrp;

	[AutoBind("./GMGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGMGroup;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtTimePeriold;

	[AutoBind("./BottomGorup/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtTimeEndGetRwd;

	[AutoBind("./BottomGorup/TimeGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_timeGroup;

	[AutoBind("./Detail/RightCoverImage/BossBattleButton", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_bossChallengeButtonRoot;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewButton;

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
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogueUICtrl>(m_goCatalogue);
		m_CatalogueUICtrl.SetRootControl(this);
		if (m_goStarGrp != null)
		{
			m_starCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStarBonusUICtrl>(m_goStarGrp);
		}
		if (m_btnSweepTickect != null)
		{
			m_btnSweepTickect.AddClickListener(OnClickSweepItem);
		}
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

	public void SetBelongUITask(UnRealSeaManualUITask p1)
	{
		m_belongtask = p1;
		m_currencyCtrl.m_belongTask = p1;
	}

	public void OnClickSweepItem()
	{
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(m_belongtask.m_Cfg.SweepItem) != null)
		{
			CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_Item, m_belongtask.m_Cfg.SweepItem, m_btnSweepTickect.gameObject);
		}
	}

	public void Show(int p1 = 0)
	{
		UpdateSweepTicket();
		m_CatalogueUICtrl.Show(p1);
		m_CatalogueUICtrl.PlayShowUIState();
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID);
			if (activityInfo == null)
			{
				m_goGMGroup.SetActiveSafely(p2: false);
			}
			else
			{
				if (m_starCtrl != null)
				{
					m_starCtrl.Show(cfg);
				}
				m_goGMGroup.SetActiveSafely(p2: true);
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
				m_timeGroup.SetActiveSafely(!OperateActivityUIUtil.IsPastActivity(activityInfo._0024eke()));
				m_txtTimePeriold.SetTextSafely(activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text));
				m_txtTimeEndGetRwd.SetTextSafely(activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024Hke().ToString(text));
			}
		}
		if (m_bossChallengeButtonCtrl != null)
		{
			m_bossChallengeButtonCtrl.UpdateButton(m_belongtask.m_Cfg.BossChallengeID);
		}
		if (m_reviewButton != null)
		{
			Color color = (XunTianJiEnterUITask.IsOpen() ? Color.white : Color.gray);
			MaskableGraphic[] componentsInChildren = m_reviewButton.GetComponentsInChildren<MaskableGraphic>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].color = color;
			}
		}
	}

	public void Refresh()
	{
		m_CatalogueUICtrl.UpdateState();
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null)
		{
			if (OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID) == null)
			{
				m_goGMGroup.SetActiveSafely(p2: false);
			}
			else if (m_starCtrl != null)
			{
				m_starCtrl.Show(cfg);
			}
		}
		if (m_bossChallengeButtonCtrl != null)
		{
			m_bossChallengeButtonCtrl.UpdateButton(m_belongtask.m_Cfg.BossChallengeID);
		}
	}

	public void UpdateSweepTicket()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_belongtask.m_Cfg.SweepItem);
		m_sweepTicketRoot.SetActiveSafely(configDataItemInfo != null);
		if (configDataItemInfo != null)
		{
			m_txtSweepTickets.SetTextSafely(m_playerContext.GamePlayer._0024Sud(m_belongtask.m_Cfg.SweepItem, ItemType.ItemType_Item).ToString());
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
