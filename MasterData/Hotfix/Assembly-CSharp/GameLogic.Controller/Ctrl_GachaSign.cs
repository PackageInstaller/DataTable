using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_GachaSign : UIController<GachaSignModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		FlushData_RefreshRewardTitle();
		FlushData_RefreshRewardInfo();
	}

	public void Proto_RequestSign(int day)
	{
		Singleton<SignRewardManager>.Get().Proto_RequestGachaSign(day);
	}

	private void FlushData_RefreshRewardTitle()
	{
		int total = Singleton<SignRewardManager>.Get().Total;
		int itemCount = Singleton<SignRewardManager>.Get().ItemCount;
		Singleton<SignalManager>.Get().Find<Signal_Flush_GachaSign_RefreshRewardTitle>()?.Invoke(total * itemCount);
	}

	private void FlushData_RefreshRewardInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_GachaSign_RefreshRewardList>()?.Invoke();
	}
}
