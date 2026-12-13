using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeFinishNetTask : BattleFinishedNetTask
{
	private int m_levelId;

	private BattleRecord m_battleRecord;

	public List<BagItem> CompletedRewards { get; private set; }

	public AbyssChallengeFinishNetTask(int _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_battleRecord = _1;
		m_autoRetry = true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbysslChallengeBattleFinishAck += OnAbyssChallengeFinishedAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbysslChallengeBattleFinishAck -= OnAbyssChallengeFinishedAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (m_playerContext != null)
		{
			flag = m_playerContext.SendAbysslChallengeBattleFinishReq(m_levelId, m_battleRecord);
		}
		return flag;
	}

	private void OnAbyssChallengeFinishedAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		CompletedRewards = _1;
		OnTransactionComplete();
	}
}
