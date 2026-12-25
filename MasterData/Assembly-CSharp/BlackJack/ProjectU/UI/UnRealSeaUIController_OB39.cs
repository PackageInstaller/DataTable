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

public class UnRealSeaUIController_OB39 : UIControllerBase
{
	public UnRealSeaManualUITask_OB39 m_belongtask;

	public UnRealSeaCatalogueUICtrl_OB39 m_CatalogueUICtrl;

	public PlayerCurrencyUIController m_currencyCtrl;

	public UnRealSeaStarBonusUICtrl m_starCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_detailAnimator;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogue;

	[AutoBind("./BottomGorup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarGrp;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./PlayerCurrency/SweepTicket/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSweepTickets;

	[AutoBind("./PlayerCurrency/SweepTicket/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSweepTickect;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimePeriold;

	[AutoBind("./BottomGorup/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimeEndGetRwd;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_goCurrency);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogueUICtrl_OB39>(m_goCatalogue);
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

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void SetBelongUITask(UnRealSeaManualUITask_OB39 p1)
	{
		m_belongtask = p1;
		if (m_currencyCtrl != null)
		{
			m_currencyCtrl.m_belongTask = p1;
		}
	}

	public void Show(int p1 = 0)
	{
		m_CatalogueUICtrl.Show(p1);
		m_CatalogueUICtrl.PlayShowUIState();
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null)
		{
			m_starCtrl.Show(cfg);
		}
		RefreshCurrencyGroup();
		RefreshTimeGroup();
	}

	public void Refresh()
	{
		m_CatalogueUICtrl.UpdateState();
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null)
		{
			m_starCtrl.Show(cfg);
		}
		RefreshCurrencyGroup();
		RefreshTimeGroup();
	}

	public void RefreshCurrencyGroup()
	{
		UpdateSweepTicket();
		m_currencyCtrl.UpdatePlayerResource();
	}

	public void UpdateSweepTicket()
	{
		if (m_txtSweepTickets != null && m_belongtask.m_Cfg != null)
		{
			m_txtSweepTickets.text = m_playerContext.GamePlayer._0024Sud(m_belongtask.m_Cfg.SweepItem, ItemType.ItemType_Item).ToString();
		}
	}

	public void RefreshTimeGroup()
	{
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID);
			if (activityInfo != null)
			{
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
				m_txtTimePeriold.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text);
				m_txtTimeEndGetRwd.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024Hke().ToString(text);
			}
		}
	}

	private void OnClickSweepItem()
	{
		if (m_belongtask.m_Cfg != null)
		{
			CommonUITask.Instance.ShowItemDescView(ItemType.ItemType_Item, m_belongtask.m_Cfg.SweepItem, m_btnSweepTickect.gameObject);
		}
	}
}
