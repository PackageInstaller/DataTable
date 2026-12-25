using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointCancelNetTask : NetWorkTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointCancelAck += OnAppointCancelAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointCancelAck -= OnAppointCancelAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendAppointCancelReq();
	}

	protected void OnAppointCancelAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
