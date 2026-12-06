using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;
using UnityEngine;

public class UI_CommonLongText : UIBase
{
	[Header("显示的信息")]
	public UILabel uiLabel_textInfo;

	public UILabel uiLabel_title;

	private Action _confirmAction;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_CommonLongText>(CallBack_InitAction);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_CommonLongText>(CallBack_InitAction);
	}

	private void CallBack_InitAction(string text, string title, Action confirm)
	{
		uiLabel_title.text = title;
		uiLabel_textInfo.text = text;
		_confirmAction = confirm;
	}

	public void CB_Confirm()
	{
		closeMe();
		_confirmAction?.Invoke();
	}
}
