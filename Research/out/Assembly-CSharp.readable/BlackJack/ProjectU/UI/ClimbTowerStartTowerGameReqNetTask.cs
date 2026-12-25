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

	public ClimbTowerStartTowerGameReqNetTask(int p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4)
		: base(10f, p2: true, p3: false)
	{
		m_towerId = p1;
		m_difficulty = p3;
		m_formationCharIds = p2;
		m_restrictIds = p4;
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

	private void OnClimbTowerStartTowerGameAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
