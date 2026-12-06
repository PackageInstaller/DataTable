using GameLogic.UI;

public class UIPop_Evaluation : UIBase
{
	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
	}

	public override void Term()
	{
		base.Term();
	}

	public void ClickGotoEvaluation()
	{
		ChannelSDKBridge.OpenURL("https://www.taptap.cn/app/431323");
		closeMe();
	}
}
