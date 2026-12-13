using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReloginUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./DialogBox", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogBoxGameObject;

	[AutoBind("./DialogBox/Buttons/RetryButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_retryLoginButton;

	[AutoBind("./DialogBox/Buttons/LoginButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnToLoginButton;

	[AutoBind("./Waiting", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_waitingGameObject;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ShowWaitForReloginConfirm()
	{
		m_dialogBoxGameObject.SetActive(value: true);
		m_waitingGameObject.SetActiveSafely(_1: false);
		m_retryLoginButton.gameObject.SetActive(value: true);
		m_returnToLoginButton.gameObject.SetActive(value: true);
	}

	public void ShowWaitReturnToLoginConfirm()
	{
		m_dialogBoxGameObject.SetActive(value: true);
		m_waitingGameObject.SetActiveSafely(_1: false);
		m_retryLoginButton.gameObject.SetActive(value: false);
		m_returnToLoginButton.gameObject.SetActive(value: true);
	}

	public void ShowWaitForReloginProcessing()
	{
		m_dialogBoxGameObject.SetActive(value: false);
		m_waitingGameObject.SetActiveSafely(_1: true);
		m_waitingGameObject.SetToUIStateExtra("Show");
	}
}
