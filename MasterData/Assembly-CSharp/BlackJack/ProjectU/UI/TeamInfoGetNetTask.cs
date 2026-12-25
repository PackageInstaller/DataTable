using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamInfoGetNetTask : ProjectUNetWorkTansactionTask
{
	private ISectionTeam m_team;

	protected override bool needHandleErrorCode => false;

	public ISectionTeam team => m_team;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamInfoGetAck += OnTeamInfoGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamInfoGetAck -= OnTeamInfoGetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamInfoGetReq();
		}
		return result;
	}

	private void OnTeamInfoGetAck(int p1, ISectionTeam p2)
	{
		m_result = p1;
		m_team = p2;
		OnTransactionComplete();
	}
}
