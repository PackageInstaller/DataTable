using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeBattleFinishNetwork : NetWorkTaskBase
{
	private BattleRecord m_record;

	public int m_levelDifficulty { get; private set; }

	public int m_levelNumber { get; private set; }

	public FaBaoChallengeBattleFinishNetwork(int _1, int _1, BattleRecord _1)
		: base(10f, true, false)
	{
		m_levelDifficulty = _1;
		m_levelNumber = _1;
		m_record = _1;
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

	private void OnEventFabaoChallengeBattleFinish(int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
