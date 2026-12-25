using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamGetReadyNetTask : ProjectUNetWorkTansactionTask
{
	protected override bool needHandleErrorCode => false;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamGetReadyAck += OnTeamGetReadyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamGetReadyAck -= OnTeamGetReadyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamGetReadyReq();
		}
		return result;
	}

	private void OnTeamGetReadyAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
