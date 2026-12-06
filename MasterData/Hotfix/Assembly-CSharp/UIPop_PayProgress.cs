using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_PayProgress : UIBase
{
	[Header("显示的信息")]
	public UILabel uiLabel_textInfo;

	public GameObject uiObj_btnComfirm;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Pay_Success>(CallBack_PaySuccess);
		Singleton<SignalManager>.Get().Subscribe<Signal_Pay_SdkCancel>(CallBack_SdkCancel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Pay_SdkFail>(CallBack_SdkFail);
		GLMisc.SetText(uiLabel_textInfo, GLMisc.StringText("Error_PayProgressStart"));
		GLMisc.SetActive(uiObj_btnComfirm, in_enable: false);
		DelayInvoke(30f, () =>
		{
			GLMisc.SetActive(uiObj_btnComfirm, in_enable: true);
		});
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Pay_Success>(CallBack_PaySuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Pay_SdkCancel>(CallBack_SdkCancel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Pay_SdkFail>(CallBack_SdkFail);
	}

	private void CallBack_PaySuccess()
	{
		closeMe();
	}

	private void CallBack_SdkCancel()
	{
		GLMisc.SetText(uiLabel_textInfo, GLMisc.StringText("Error_PaySdkCancel"));
		GLMisc.SetActive(uiObj_btnComfirm, in_enable: true);
	}

	private void CallBack_SdkFail()
	{
		GLMisc.SetText(uiLabel_textInfo, GLMisc.StringText("Error_PaySdkFail"));
		GLMisc.SetActive(uiObj_btnComfirm, in_enable: true);
	}
}
