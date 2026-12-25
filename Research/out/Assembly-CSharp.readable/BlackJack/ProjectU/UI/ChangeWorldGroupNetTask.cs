using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class ChangeWorldGroupNetTask : ProjectUNetWorkTansactionTask
{
	private int m_groupId;

	public int GroupId => m_groupId;

	public ChangeWorldGroupNetTask(int p1)
	{
		m_groupId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnChangeWorldGroup += OnChangeWorldGroup;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnChangeWorldGroup -= OnChangeWorldGroup;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendChangeWorldGroupReq(m_groupId);
		}
		return result;
	}

	private void OnChangeWorldGroup(int p1, int p2, int p3)
	{
		m_result = p1;
		m_groupId = p2;
		OnTransactionComplete();
	}
}
