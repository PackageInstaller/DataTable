using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainGetNodesNetTask : ProjectUNetWorkTansactionTask
{
	private int m_id;

	protected override bool needHandleErrorCode => false;

	public int id => m_id;

	public MountainGetNodesNetTask(int p1)
	{
		m_id = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainGetNodes += OnMountainGetNodes;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainGetNodes -= OnMountainGetNodes;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainGetNodesReq(m_id);
		}
		return result;
	}

	private void OnMountainGetNodes(int p1, int p2)
	{
		m_result = p1;
		m_id = p2;
		OnTransactionComplete();
	}
}
