using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	protected override bool needHandleErrorCode => false;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamBattleStartAck += OnTeamBattleStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamBattleStartAck -= OnTeamBattleStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamBattleStartReq();
		}
		return result;
	}

	private void OnTeamBattleStartAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
