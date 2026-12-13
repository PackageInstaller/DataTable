using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HotSpringGetBroadcastInfoNetwork : NetWorkTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHotSpringGetBroadcastInfoAck += OnHotSpringGetBroadcastInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHotSpringGetBroadcastInfoAck -= OnHotSpringGetBroadcastInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendHotSpringGetBroadcastInfoReq();
		}
		return false;
	}

	private void OnHotSpringGetBroadcastInfoAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
