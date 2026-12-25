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

public sealed class UnRealSeaUIController_V3 : UIControllerBase
{
	private float m_refreshTimer;

	private UnRealSeaCatalogueUICtrl_V3 m_CatalogueUICtrl;

	private PlayerCurrencyUIController m_currencyCtrl;

	public UnRealSeaManualUITask_V3 m_belongtask;

	private UnRealSeaStarBonusUICtrl m_starCtrl;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./PlayerCurrency/SweepTicket", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtSweepTicketObj;

	[AutoBind("./PlayerCurrency/SweepTicket/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtSweepTickets;

	[AutoBind("./PlayerCurrency/SweepTicket/ClickAreaButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnSweepTickect;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogue;

	[AutoBind("./BottomGorup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarGrp;

	[AutoBind("./GMGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGMGroup;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimePeriold;

	[AutoBind("./BottomGorup/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimeEndGetRwd;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_goCurrency != null)
		{
			m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_goCurrency);
			m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		}
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogueUICtrl_V3>(m_goCatalogue);
		m_CatalogueUICtrl.SetRootControl(this);
		m_starCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStarBonusUICtrl>(m_goStarGrp);
		if (m_btnSweepTickect != null)
		{
			m_btnSweepTickect.AddClickListener(OnClickSweepItem);
		}
	}

	public override void Clear()
	{
		if (m_currencyCtrl != null)
		{
			m_currencyCtrl.Clear();
		}
		base.Clear();
	}

	public void SetBelongUITask(UnRealSeaManualUITask_V3 p1)
	{
		m_belongtask = p1;
	}

	public void OnClickSweepItem()
	{
		CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_Item, m_belongtask.m_Cfg.SweepItem, m_btnSweepTickect.gameObject);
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
				return;
			}
			m_starCtrl.Show(cfg);
			m_goGMGroup.SetActiveSafely(p2: true);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_txtTimePeriold.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text);
			m_txtTimeEndGetRwd.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024Hke().ToString(text);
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
			else
			{
				m_starCtrl.Show(cfg);
			}
		}
	}

	public void UpdateSweepTicket()
	{
		if (m_belongtask != null)
		{
			m_txtSweepTicketObj.SetActiveSafely(m_belongtask.m_Cfg.SweepItem > 0);
			if (m_txtSweepTickets != null)
			{
				m_txtSweepTickets.text = m_playerContext.GamePlayer._0024Sud(m_belongtask.m_Cfg.SweepItem, ItemType.ItemType_Item).ToString();
			}
		}
	}

	public void Update()
	{
	}
}
