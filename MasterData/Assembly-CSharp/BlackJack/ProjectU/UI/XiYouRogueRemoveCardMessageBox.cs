using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueRemoveCardMessageBox : UIControllerBase
{
	private Action<bool> ActionOnConfirmChoose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/Detail/TopTitle/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_messageTitleState;

	[AutoBind("./Root/Detail/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_messageText;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Root/Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			OnChooseConfirm();
		});
		m_cancelBtn.AddClickListener(() =>
		{
			OnChooseConfirm();
		});
		m_confirmBtn.AddClickListener(() =>
		{
			OnChooseConfirm(_1: true);
		});
	}

	public void ShowUI(string _1, bool _1, Action<bool> _1)
	{
		ActionOnConfirmChoose = _1;
		m_messageText.SetTextSafely(_1);
		m_messageTitleState.SetToUIStateExtra(_1 ? "Remove" : "Custom");
		m_mainState.SetToUIStateExtra("Show");
	}

	private void OnChooseConfirm(bool _1 = false)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && ActionOnConfirmChoose != null)
			{
				ActionOnConfirmChoose(_1);
			}
		});
	}
}
