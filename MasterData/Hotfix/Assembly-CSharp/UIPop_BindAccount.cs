using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;

public class UIPop_BindAccount : UIBase
{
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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Account_BindAccount>(CallBack_RefreshAccount);
	}

	public override void RequestData()
	{
		base.RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Account_BindAccount>(CallBack_RefreshAccount);
	}

	public void CB_BindGoogle()
	{
	}

	public void CB_BindFacebook()
	{
	}

	public void CB_Signout()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_SignoutStep });
	}

	private void CallBack_RefreshAccount(string channelId, string acountId)
	{
	}
}
