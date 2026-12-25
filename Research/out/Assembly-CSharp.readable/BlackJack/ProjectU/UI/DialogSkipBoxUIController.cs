using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogSkipBoxUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_title;

	[AutoBind("./Detail/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_contentText;

	[AutoBind("./Detail/ButtonGroup/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_skipToggle;

	[AutoBind("./Detail/ButtonGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/SkipButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_confirmButtonText;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_cancelButton;

	[AutoBind("./Detail/ButtonGroup/CancelButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_cancelButtonText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_skipToggle", OnSkipToggleSwitch);
	}

	public UIProcess PanelShowHideUIProcessGet(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close"));
	}

	public void UpdateInfo(string p1, string p2, string p3, string p4)
	{
		m_title.text = p1;
		m_contentText.text = p2;
		m_confirmButtonText.text = p3;
		m_cancelButtonText.text = p4;
		m_skipToggle.isOn = false;
	}

	private void OnSkipToggleSwitch(UIControllerBase p1, bool p2)
	{
		bool p3 = !p2;
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SkipDialogue, p3);
	}
}
