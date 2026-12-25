using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class VoucherMessageBoxUIController : UIControllerBase
{
	public Action<bool> ActionOnConfirm;

	public Action ActionOnCancel;

	private bool m_use = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/TextGroup/NumberGroup/Number", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_showPrice;

	[AutoBind("./Detail/TextGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useVoucherBtn;

	[AutoBind("./Detail/TextGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_useVoucherState;

	[AutoBind("./Detail/TextGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_notUseBtn;

	[AutoBind("./Detail/TextGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_notUseState;

	[AutoBind("./Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_useVoucherBtn.AddClickListener(() =>
		{
			OnChooseVoucherBtnClick(p1: true);
		});
		m_notUseBtn.AddClickListener(() =>
		{
			OnChooseVoucherBtnClick(p1: false);
		});
		m_confirmBtn.AddClickListener(OnConfirmBtnClick);
		m_cancelBtn.AddClickListener(OnCancelBtnClick);
	}

	public void ShowUI(int p1, bool p2 = true)
	{
		m_showPrice.SetTextSafely(p1);
		OnChooseVoucherBtnClick(p2);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnChooseVoucherBtnClick(bool p1)
	{
		m_use = p1;
		m_useVoucherState.SetToUIStateExtra(p1 ? "Agree" : "None");
		m_notUseState.SetToUIStateExtra(p1 ? "None" : "Agree");
	}

	private void OnConfirmBtnClick()
	{
		if (ActionOnConfirm != null)
		{
			ActionOnConfirm(m_use);
		}
	}

	private void OnCancelBtnClick()
	{
		if (ActionOnCancel != null)
		{
			ActionOnCancel();
		}
	}
}
