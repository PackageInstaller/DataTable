using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaUIController_V5 : UIControllerBase
{
	private float m_refreshTimer;

	private UnRealSeaCatalogueUICtrl_V5 m_CatalogueUICtrl;

	private PlayerCurrencyUIController m_currencyCtrl;

	public UnRealSeaManualUITask_V5 m_belongtask;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogue;

	[AutoBind("./GMGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGMGroup;

	[AutoBind("./Detail/LeftCoverImage/PaiziImage/PanelMiddle/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/LeftCoverImage/PaiziImage/PanelMiddle/NameText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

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
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogueUICtrl_V5>(m_goCatalogue);
		m_CatalogueUICtrl.SetRootControl(this);
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
	}

	public void SetBelongUITask(UnRealSeaManualUITask_V5 p1)
	{
		m_belongtask = p1;
		m_currencyCtrl.m_belongTask = p1;
	}

	public void Show(int p1, int p2 = 0)
	{
		m_CatalogueUICtrl.Show(p2);
		m_CatalogueUICtrl.PlayShowUIState();
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null && OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID) == null)
		{
			m_goGMGroup.SetActiveSafely(p2: false);
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(p1);
		m_titleText.SetTextSafely(configDataTianDiCollectXunTianJiInfo.SectionName);
		m_titleText2.SetTextSafely(configDataTianDiCollectXunTianJiInfo.SectionName);
	}

	public void Refresh()
	{
		m_CatalogueUICtrl.UpdateState();
		ConfigDataUnrealSeaSetting cfg = m_belongtask.m_Cfg;
		if (cfg != null && OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID) == null)
		{
			m_goGMGroup.SetActiveSafely(p2: false);
		}
	}
}
