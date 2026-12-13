using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class DelegateMissionRefreshSharedNetTask : ProjectUNetWorkTansactionTask
{
	private int m_missionId;

	public DelegateMissionRefreshSharedNetTask(int _1)
	{
		m_missionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnRefreshSharedDelegateMissionAck += OnRefreshSharedDelegateMissionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnRefreshSharedDelegateMissionAck -= OnRefreshSharedDelegateMissionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendRefreshSharedDelegateMissionReq(m_missionId);
		}
		return result;
	}

	private void OnRefreshSharedDelegateMissionAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
