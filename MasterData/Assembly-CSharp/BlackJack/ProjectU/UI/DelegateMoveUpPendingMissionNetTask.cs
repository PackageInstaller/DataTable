using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class DelegateMoveUpPendingMissionNetTask : ProjectUNetWorkTansactionTask
{
	private int m_index;

	public DelegateMoveUpPendingMissionNetTask(int _1)
	{
		m_index = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUpPendingDelegateMissionIndexAck += OnUpPendingDelegateMissionIndexAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUpPendingDelegateMissionIndexAck -= OnUpPendingDelegateMissionIndexAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendUpPendingDelegateMissionIndexReq(m_index);
		}
		return result;
	}

	private void OnUpPendingDelegateMissionIndexAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
