using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class DelegateMissionRefreshCooperateNetTask : ProjectUNetWorkTansactionTask
{
	private int m_missionId;

	public DelegateMissionRefreshCooperateNetTask(int _1)
	{
		m_missionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnRefreshCooperateDelegateMissionAck += OnRefreshCooperateDelegateMissionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnRefreshCooperateDelegateMissionAck -= OnRefreshCooperateDelegateMissionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendRefreshCooperateDelegateMissionReq(m_missionId);
		}
		return result;
	}

	private void OnRefreshCooperateDelegateMissionAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
