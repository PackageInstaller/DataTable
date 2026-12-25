using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetGlobalEventOfChasmInfoNetwork : NetWorkTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetGlobalEventOfChasmInfoAck += OnGetGlobalEventOfChasmInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetGlobalEventOfChasmInfoAck -= OnGetGlobalEventOfChasmInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return flag | projectUPlayerContext.SendGetGlobalEventOfChasmInfoReq();
	}

	private void OnGetGlobalEventOfChasmInfoAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
