using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UploadLogSelectUIController : UIControllerBase
{
	private const int ThreeDays = 3;

	private const int TenDays = 10;

	private const string ShowStateName = "Show";

	private const string CloseStateName = "Close";

	private const string SelectStateName = "Select";

	private const string UnselectStateName = "Unselect";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/UploadlogGroup/ThreeToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_threeToggleButton;

	[AutoBind("./Detail/UploadlogGroup/TenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tenToggleButton;

	[AutoBind("./Detail/UploadlogGroup/ThreeToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_threeToggleStateCtrl;

	[AutoBind("./Detail/UploadlogGroup/TenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tenToggleStateCtrl;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmButtonStateCtrl;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshSelectedDays(int p1)
	{
		SetToggleState(m_threeToggleStateCtrl, p1 == 3);
		SetToggleState(m_tenToggleStateCtrl, p1 == 10);
	}

	private void SetToggleState(CommonUIStateController p1, bool p2)
	{
		if (!(p1 == null))
		{
			p1.SetToUIStateExtra(p2 ? "Select" : "Unselect", p2: true);
		}
	}
}
