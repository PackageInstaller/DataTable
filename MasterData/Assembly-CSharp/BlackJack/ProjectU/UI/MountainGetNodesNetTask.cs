using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainGetNodesNetTask : ProjectUNetWorkTansactionTask
{
	private int m_id;

	protected override bool needHandleErrorCode => false;

	public int id => m_id;

	public MountainGetNodesNetTask(int _1)
	{
		m_id = _1;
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

	private void OnMountainGetNodes(int _1, int _1)
	{
		m_result = _1;
		m_id = _1;
		OnTransactionComplete();
	}
}
