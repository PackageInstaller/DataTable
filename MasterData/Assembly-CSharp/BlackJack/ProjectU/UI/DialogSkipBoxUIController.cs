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

	public UIProcess PanelShowHideUIProcessGet(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close"));
	}

	public void UpdateInfo(string _1, string _1, string _1, string _1)
	{
		m_title.text = _1;
		m_contentText.text = _1;
		m_confirmButtonText.text = _1;
		m_cancelButtonText.text = _1;
		m_skipToggle.isOn = false;
	}

	private void OnSkipToggleSwitch(UIControllerBase _1, bool _1)
	{
		bool flag = !_1;
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SkipDialogue, flag);
	}
}
