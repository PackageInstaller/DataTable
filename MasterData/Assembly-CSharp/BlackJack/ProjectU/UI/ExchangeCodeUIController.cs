using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ExchangeCodeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./MainRoot/ComfirmBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_comfirmBtn;

	[AutoBind("./MainRoot/CancalBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancalBtn;

	[AutoBind("./MainRoot/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public event Action EventOnClose;

	public event Action EventOnCancel;

	public event Action<string> EventOnConfirm;

	public UIProcess CreateShowPanelState(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Open" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_inputField.ActivateInputField();
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(m_inputField.gameObject);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnQuitCb);
		m_cancalBtn.onClick.AddListener(OnCancelCb);
		m_comfirmBtn.onClick.AddListener(OnConfirmCb);
		m_inputField.onValueChanged.AddListener(OnUserFieldTextChange);
	}

	private void OnQuitCb()
	{
		m_inputField.text = "";
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnCancelCb()
	{
		m_inputField.text = "";
		if (EventOnCancel != null)
		{
			EventOnCancel();
		}
	}

	private void OnConfirmCb()
	{
		string text = m_inputField.text;
		if (EventOnConfirm != null)
		{
			EventOnConfirm(text);
		}
	}

	private void OnUserFieldTextChange(string _1)
	{
		if (_1 == null)
		{
			_1 = m_inputField.text;
		}
		if (_1 != "")
		{
			m_inputField.text = _1.Replace(" ", "");
		}
	}
}
