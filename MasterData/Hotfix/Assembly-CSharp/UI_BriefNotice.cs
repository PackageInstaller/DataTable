using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;
using UnityEngine;

public class UI_BriefNotice : UIBase
{
	[Header("显示的信息")]
	public UILabel uiLabel_content;

	private Action _sureAction;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_BriefNotice>(CallBack_InitAction);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BriefNotice>(CallBack_InitAction);
	}

	private void CallBack_InitAction(string text, Action sure)
	{
		uiLabel_content.text = text;
		_sureAction = sure;
	}

	public void CB_Sure()
	{
		CB_BottomBack();
		_sureAction?.Invoke();
	}
}
