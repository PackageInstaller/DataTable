using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_RogueMoneyGet : UIBase
{
	public UILabel label_money;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueMoneyGet_RefreshMoney>(CallBack_RefreshMoney);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueMoneyGet_RefreshMoney>(CallBack_RefreshMoney);
	}

	public void CallBack_RefreshMoney(int money)
	{
		GLMisc.SetText(label_money, "+" + money);
		DelayInvoke(1.5f, CB_BottomBack);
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
