using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class ChangeWorldGroupNetTask : ProjectUNetWorkTansactionTask
{
	private int m_groupId;

	public int GroupId => m_groupId;

	public ChangeWorldGroupNetTask(int _1)
	{
		m_groupId = _1;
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

	private void OnChangeWorldGroup(int _1, int _1, int _1)
	{
		m_result = _1;
		m_groupId = _1;
		OnTransactionComplete();
	}
}
