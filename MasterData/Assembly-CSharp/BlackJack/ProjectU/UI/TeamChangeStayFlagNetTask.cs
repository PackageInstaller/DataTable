using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamChangeStayFlagNetTask : ProjectUNetWorkTansactionTask
{
	private bool m_value;

	public TeamChangeStayFlagNetTask(bool p1)
	{
		m_value = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamChangeStayFlagAck += OnTeamChangeStayFlagAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamChangeStayFlagAck -= OnTeamChangeStayFlagAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamChangeStayFlagReq(m_value);
		}
		return result;
	}

	private void OnTeamChangeStayFlagAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
