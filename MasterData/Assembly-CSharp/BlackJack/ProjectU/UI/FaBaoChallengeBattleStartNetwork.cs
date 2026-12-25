using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeBattleStartNetwork : NetWorkTaskBase
{
	public int m_battleSceneCnfId { get; private set; }

	public int m_levelDifficulty { get; private set; }

	public int m_levelNumber { get; private set; }

	public FaBaoChallengeBattleStartNetwork(int p1, int p2, int p3)
		: base(10f, p2: true, p3: false)
	{
		m_battleSceneCnfId = p1;
		m_levelDifficulty = p2;
		m_levelNumber = p3;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendFaBaoChallengeBattleStartReq(m_levelDifficulty, m_levelNumber);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoChallengeBattleStartAck += OnEventFabaoChallengeBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoChallengeBattleStartAck -= OnEventFabaoChallengeBattleStart;
		}
	}

	private void OnEventFabaoChallengeBattleStart(int p1, int p2, int p3, BattleBeginInfo p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
