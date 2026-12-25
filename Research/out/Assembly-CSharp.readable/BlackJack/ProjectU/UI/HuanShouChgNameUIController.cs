using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouChgNameUIController : UIControllerBase
{
	private int m_playerNameLimit = 5;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_changeNameInputField;

	[AutoBind("./Detail/ReviseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeNameBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_changeNameInputField.onValueChanged.AddListener(OnChangeNameInputField_OnEndEdit);
	}

	private void OnChangeNameInputField_OnEndEdit(string p1)
	{
		if (m_playerNameLimit > 0 && p1.Length > m_playerNameLimit)
		{
			m_changeNameInputField.text = p1.Substring(0, m_playerNameLimit);
		}
	}
}
