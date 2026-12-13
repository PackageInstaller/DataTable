using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_activityId;

	private int m_levelId;

	public int levelId => m_levelId;

	public UnrealSeaBattleStartNetTask(int _1, int _1)
	{
		m_activityId = _1;
		m_levelId = _1;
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

	private void OnUnrealSeaBattleStartAck(int _1, int _1, int _1)
	{
		m_result = _1;
		m_activityId = _1;
		m_levelId = _1;
		OnTransactionComplete();
	}
}
