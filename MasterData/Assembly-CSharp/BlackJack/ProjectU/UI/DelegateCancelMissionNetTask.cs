using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class DelegateCancelMissionNetTask : ProjectUNetWorkTansactionTask
{
	private int m_missionId;

	protected override bool needHandleErrorCode => false;

	public DelegateCancelMissionNetTask(int _1)
	{
		m_missionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnCancelDelegateMissionAck += OnCancelDelegateMissionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnCancelDelegateMissionAck -= OnCancelDelegateMissionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendCancelDelegateMissionReq(m_missionId);
		}
		return result;
	}

	private void OnCancelDelegateMissionAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
