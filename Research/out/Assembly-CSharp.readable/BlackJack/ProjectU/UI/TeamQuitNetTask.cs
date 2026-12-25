using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamQuitNetTask : ProjectUNetWorkTansactionTask
{
	protected override bool needHandleErrorCode => false;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamQuitAck += OnTeamQuitAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamQuitAck -= OnTeamQuitAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamQuitReq();
		}
		return result;
	}

	private void OnTeamQuitAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
