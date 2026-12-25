using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainEventNodeSelectIndexNetTask : ProjectUNetWorkTansactionTask
{
	private int m_index;

	public int index => m_index;

	public MountainEventNodeSelectIndexNetTask(int p1)
	{
		m_index = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainEventNodeSelectIndex += OnMountainEventNodeSelectIndex;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainEventNodeSelectIndex -= OnMountainEventNodeSelectIndex;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainEventNodeSelectIndexReq(m_index);
		}
		return result;
	}

	private void OnMountainEventNodeSelectIndex(int p1, int p2)
	{
		m_result = p1;
		m_index = p2;
		OnTransactionComplete();
	}
}
