using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UIPop_MessagePic : UIBase
{
	private static readonly string PIC_PATH = "Message/Pic";

	public UITexture uiTexture_pic;

	private Ctrl_Message _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshPic>(CallBack_RefreshPicInfo);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Message>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RefreshPic();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshPic>(CallBack_RefreshPicInfo);
	}

	private void CallBack_RefreshPicInfo(MessageData_Dialog giftData)
	{
		if (giftData != null && !string.IsNullOrEmpty(giftData.pic))
		{
			uiTexture_pic.mainTexture = GLMisc.LoadUITexture(giftData.pic, PIC_PATH);
		}
	}
}
