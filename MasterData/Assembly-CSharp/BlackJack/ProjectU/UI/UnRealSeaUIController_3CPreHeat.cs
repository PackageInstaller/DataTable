using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaUIController_3CPreHeat : UIControllerBase
{
	private float m_refreshTimer;

	private UnRealSeaCatalogueUICtrl_3CPreHeat m_CatalogueUICtrl;

	private PlayerCurrencyUIController m_currencyCtrl;

	public UnRealSeaManualUITask_3CPreHeat m_belongtask;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogue;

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
		m_CatalogueUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaCatalogueUICtrl_3CPreHeat>(m_goCatalogue);
		m_CatalogueUICtrl.SetRootControl(this);
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
	}

	public void SetBelongUITask(UnRealSeaManualUITask_3CPreHeat p1)
	{
		m_belongtask = p1;
		m_currencyCtrl.m_belongTask = p1;
	}

	public void Show()
	{
		m_CatalogueUICtrl.Show();
	}

	public void Refresh()
	{
		m_CatalogueUICtrl.UpdateState();
	}
}
