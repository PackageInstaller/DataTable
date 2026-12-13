using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectEntryUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmButtonStateController;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/CoveredButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_coveredButton;

	[AutoBind("./Detail/TextGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_capacityText;

	[AutoBind("./Detail/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
	}
}
