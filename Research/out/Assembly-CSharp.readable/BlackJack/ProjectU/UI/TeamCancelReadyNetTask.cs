using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamCancelReadyNetTask : ProjectUNetWorkTansactionTask
{
	protected override bool needHandleErrorCode => false;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamCancelReadyAck += OnTeamCancelReadyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamCancelReadyAck -= OnTeamCancelReadyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamCancelReadyReq();
		}
		return result;
	}

	private void OnTeamCancelReadyAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
