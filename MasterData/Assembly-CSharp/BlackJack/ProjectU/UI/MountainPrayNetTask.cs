using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainPrayNetTask : ProjectUNetWorkTansactionTask
{
	private int m_id;

	public int id => m_id;

	public MountainPrayNetTask(int _1)
	{
		m_id = _1;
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

	private void OnMountainPray(int _1, int _1)
	{
		m_result = _1;
		m_id = _1;
		OnTransactionComplete();
	}
}
