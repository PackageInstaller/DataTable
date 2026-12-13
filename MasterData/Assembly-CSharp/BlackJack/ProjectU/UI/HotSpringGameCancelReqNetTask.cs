using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameCancelReqNetTask : NetWorkTaskBase<HotSpringGameCancelReqNetTask>
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHotSpringCancelGameAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnHotSpringCancelGameAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendHotSpringCancelGameReq();
	}

	protected void OnNetWorkAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
