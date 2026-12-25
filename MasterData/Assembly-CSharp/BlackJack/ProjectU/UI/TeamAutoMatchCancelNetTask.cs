using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamAutoMatchCancelNetTask : ProjectUNetWorkTansactionTask
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamAutoMatchCancelAck += OnTeamAutoMatchCancelAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamAutoMatchCancelAck -= OnTeamAutoMatchCancelAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamAutoMatchCancelReq();
		}
		return result;
	}

	private void OnTeamAutoMatchCancelAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
