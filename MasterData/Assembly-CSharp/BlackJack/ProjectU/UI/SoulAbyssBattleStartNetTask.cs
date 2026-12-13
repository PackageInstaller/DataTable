using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_levelId;

	public SoulAbyssBattleStartNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnAbysslChallengeBattleStartAck += OnSoulAbyssBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnAbysslChallengeBattleStartAck -= OnSoulAbyssBattleStart;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendAbysslChallengeBattleStartReq(m_levelId);
		}
		return result;
	}

	private void OnSoulAbyssBattleStart(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
