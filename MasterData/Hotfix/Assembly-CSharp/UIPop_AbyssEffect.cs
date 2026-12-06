using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_AbyssEffect : UIBase
{
	public UILabel label_title;

	public UILabel label_desc;

	public UI2DSprite sprite_icon;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssEnvPop_RefreshData>(CallBack_RefreshData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssEnvPop_RefreshData>(CallBack_RefreshData);
	}

	private void CallBack_RefreshData(string name, string desc)
	{
		GLMisc.SetText(label_title, name);
		GLMisc.SetText(label_desc, desc);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
