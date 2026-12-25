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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(CareerType p1, Vector2 p2, GameObject p3)
	{
		m_panelCtrl.UpdatePanel(p1);
		m_adjustComponent.Init(p2);
		m_adjustComponent.AdjustPosition(p3);
	}
}
