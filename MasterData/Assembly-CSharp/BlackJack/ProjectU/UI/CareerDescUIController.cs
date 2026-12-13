using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CareerDescUIController : UIControllerBase
{
	private CareerDescPanelUIController m_panelCtrl;

	private PopWindowPositionAdjustComponent m_adjustComponent;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelRoot;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_panelCtrl = GameObjectUtility.AddControllerToGameObject<CareerDescPanelUIController>(m_panelRoot);
		m_adjustComponent = m_panelRoot.gameObject.AddComponent<PopWindowPositionAdjustComponent>();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(CareerType _1, Vector2 _1, GameObject _1)
	{
		m_panelCtrl.UpdatePanel(_1);
		m_adjustComponent.Init(_1);
		m_adjustComponent.AdjustPosition(_1);
	}
}
