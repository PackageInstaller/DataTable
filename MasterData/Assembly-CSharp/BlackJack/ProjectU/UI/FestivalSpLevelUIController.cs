using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalSpLevelUIController : UIControllerBase
{
	public FestivalSpLevelUITask m_belongtask;

	private FestivalSpCatalogueLevelController m_catalogueUICtrl;

	private PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		m_catalogueUICtrl.ShowView();
	}

	public void SetBelongUITask(FestivalSpLevelUITask p1)
	{
		m_belongtask = p1;
		m_currencyCtrl.m_belongTask = p1;
	}

	public void CleanCache()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrency);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_catalogueUICtrl = GameObjectUtility.AddControllerToGameObject<FestivalSpCatalogueLevelController>(m_detail);
		m_catalogueUICtrl.SetRootControl(this);
	}
}
