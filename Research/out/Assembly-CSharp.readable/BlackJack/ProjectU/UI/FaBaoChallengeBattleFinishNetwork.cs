using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeBattleFinishNetwork : NetWorkTaskBase
{
	private BattleRecord m_record;

	public int m_levelDifficulty { get; private set; }

	public int m_levelNumber { get; private set; }

	public FaBaoChallengeBattleFinishNetwork(int p1, int p2, BattleRecord p3)
		: base(10f, p2: true, p3: false)
	{
		m_levelDifficulty = p1;
		m_levelNumber = p2;
		m_record = p3;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendFaBaoChallengeBattleFinishReq(m_levelDifficulty, m_levelNumber, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoChallengeBattleFinishAck += OnEventFabaoChallengeBattleFinish;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFaBaoChallengeBattleFinishAck -= OnEventFabaoChallengeBattleFinish;
		}
	}

	private void OnEventFabaoChallengeBattleFinish(int p1, int p2, int p3, bool p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
