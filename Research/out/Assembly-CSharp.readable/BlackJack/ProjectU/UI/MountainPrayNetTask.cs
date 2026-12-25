using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainPrayNetTask : ProjectUNetWorkTansactionTask
{
	private int m_id;

	public int id => m_id;

	public MountainPrayNetTask(int p1)
	{
		m_id = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainPray += OnMountainPray;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainPray -= OnMountainPray;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainPray(m_id);
		}
		return result;
	}

	private void OnMountainPray(int p1, int p2)
	{
		m_result = p1;
		m_id = p2;
		OnTransactionComplete();
	}
}
