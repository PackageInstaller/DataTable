using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainEventNodeSelectIndexNetTask : ProjectUNetWorkTansactionTask
{
	private int m_index;

	public int index => m_index;

	public MountainEventNodeSelectIndexNetTask(int _1)
	{
		m_index = _1;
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

	private void OnMountainEventNodeSelectIndex(int _1, int _1)
	{
		m_result = _1;
		m_index = _1;
		OnTransactionComplete();
	}
}
