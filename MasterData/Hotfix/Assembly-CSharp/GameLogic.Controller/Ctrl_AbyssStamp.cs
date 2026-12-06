using Framework.Helper;
using Framework.Signal;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_AbyssStamp : UIController<AbyssStampModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		Model.Init();
		FlushData_RefreshStampData();
	}

	private void FlushData_RefreshStampData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssStamp_RefreshList>()?.Invoke();
	}
}
