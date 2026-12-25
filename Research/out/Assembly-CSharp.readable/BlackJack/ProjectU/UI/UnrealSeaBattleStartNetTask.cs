using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_activityId;

	private int m_levelId;

	public int levelId => m_levelId;

	public UnrealSeaBattleStartNetTask(int p1, int p2)
	{
		m_activityId = p1;
		m_levelId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUnrealSeaBattleStartAck += OnUnrealSeaBattleStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUnrealSeaBattleStartAck -= OnUnrealSeaBattleStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendUnrealSeaBattleStart(m_activityId, m_levelId);
		}
		return result;
	}

	private void OnUnrealSeaBattleStartAck(int p1, int p2, int p3)
	{
		m_result = p1;
		m_activityId = p2;
		m_levelId = p3;
		OnTransactionComplete();
	}
}
