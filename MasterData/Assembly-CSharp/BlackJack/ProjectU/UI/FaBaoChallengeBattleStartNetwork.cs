using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeBattleStartNetwork : NetWorkTaskBase
{
	public int m_battleSceneCnfId { get; private set; }

	public int m_levelDifficulty { get; private set; }

	public int m_levelNumber { get; private set; }

	public FaBaoChallengeBattleStartNetwork(int _1, int _1, int _1)
		: base(10f, true, false)
	{
		m_battleSceneCnfId = _1;
		m_levelDifficulty = _1;
		m_levelNumber = _1;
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

	private void OnEventFabaoChallengeBattleStart(int _1, int _1, int _1, BattleBeginInfo _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
