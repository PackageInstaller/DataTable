using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;
using UnityEngine;

public class UI_OverExpTip : UIBase
{
	[Header("动效控制器")]
	public DEffect_TipShow DEffectTipShow;

	private Action _action;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_OverExpTipCallBack>(CallBack_InitAction);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_OverExpTipCallBack>(CallBack_InitAction);
	}

	private void CallBack_InitAction(Action action)
	{
		_action = action;
	}

	public void CB_Quit()
	{
		DEffectTipShow.FinishDone(CB_BottomBack);
	}

	public void CB_Enter()
	{
		CB_Quit();
		_action?.Invoke();
	}
}
