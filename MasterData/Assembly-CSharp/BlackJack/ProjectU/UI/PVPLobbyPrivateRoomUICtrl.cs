using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyPrivateRoomUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Detail/QuXiaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBtn;

	[AutoBind("./Detail/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	[AutoBind("./Detail/IdInputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_idInput;

	[AutoBind("./Detail/PwdInputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_pwdInput;

	public event Action EventOnQuitBtnClick;

	public event Action EventOnConfirmBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.onClick.AddListener(OnQuitBtnClick);
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_confirmBtn.onClick.AddListener(OnConfrimBtnClick);
		m_pwdInput.characterLimit = PVPLobbyUtils.m_roomPwdLength;
		m_pwdInput.onValueChanged.AddListener(OnPwdInputValueChange);
		m_idInput.onValueChanged.AddListener(OnIdInputValueChange);
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnConfrimBtnClick()
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick();
		}
	}

	public void ClearInputFile()
	{
		m_idInput.text = "";
		m_pwdInput.text = "";
	}

	private void OnIdInputValueChange(string p1)
	{
		string text = "";
		for (int i = 0; i < p1.Length; i++)
		{
			char c = p1.get_Chars(i);
			if (c >= '0' && c <= '9')
			{
				text += c;
			}
		}
		if (text != p1)
		{
			m_idInput.text = text;
		}
	}

	private void OnPwdInputValueChange(string p1)
	{
		string text = "";
		for (int i = 0; i < p1.Length; i++)
		{
			char c = p1.get_Chars(i);
			if (c >= '0' && c <= '9')
			{
				text += c;
			}
		}
		if (text != p1)
		{
			m_pwdInput.text = text;
		}
	}
}
