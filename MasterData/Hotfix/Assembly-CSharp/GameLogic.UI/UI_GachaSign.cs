using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.UI;

public class UI_GachaSign : UIBase
{
	public UILabel uiLabel_tip;

	public DList_GachaSign dList_sign;

	private Ctrl_GachaSign _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GachaSign_RefreshRewardTitle>(CallBack_RefreshRewardTitle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GachaSign_RefreshRewardState>(CallBack_RefreshRewardState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GachaSign_RefreshRewardList>(CallBack_RefreshRewardList);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_GachaSign>();
		dList_sign.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GachaSign_RefreshRewardTitle>(CallBack_RefreshRewardTitle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GachaSign_RefreshRewardState>(CallBack_RefreshRewardState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GachaSign_RefreshRewardList>(CallBack_RefreshRewardList);
	}

	private void CallBack_RefreshRewardList()
	{
		dList_sign.InitList();
		dList_sign.ResetDList();
	}

	private void CallBack_RefreshRewardTitle(int total)
	{
		uiLabel_tip.text = total.ToString();
	}

	private void CallBack_RefreshRewardState(int day)
	{
		dList_sign.RefreshRewardState(day);
	}
}
