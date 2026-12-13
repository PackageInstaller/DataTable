using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerStartTowerGameReqNetTask : NetWorkTaskBase
{
	private int m_difficulty;

	public int m_towerId { get; private set; }

	public IEnumerable<int> m_formationCharIds { get; private set; }

	public IEnumerable<int> m_restrictIds { get; private set; }

	public ClimbTowerStartTowerGameReqNetTask(int _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1)
		: base(10f, true, false)
	{
		m_towerId = _1;
		m_difficulty = _1;
		m_formationCharIds = _1;
		m_restrictIds = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerStartTowerGameAck += OnClimbTowerStartTowerGameAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerStartTowerGameAck -= OnClimbTowerStartTowerGameAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerStartTowerGameReq(m_towerId, m_formationCharIds, m_difficulty, m_restrictIds);
		}
		return flag;
	}

	private void OnClimbTowerStartTowerGameAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
