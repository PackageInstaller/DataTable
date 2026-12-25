using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeCompletedInfoQueryNetTask : ProjectUNetWorkTansactionTask
{
	private string m_userId;

	private int m_levelId;

	private bool m_isOldRank;

	public AbysslChallengeLevelCompletedInfo CompletedInfo { get; private set; }

	public AbyssChallengeCompletedInfoQueryNetTask(string p1, int p2, bool p3)
	{
		m_userId = p1;
		m_levelId = p2;
		m_isOldRank = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbysslChallengeQueryTopDamageCompletedInfoAck += OnAbysslChallengeQueryTopDamageCompletedInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbysslChallengeQueryTopDamageCompletedInfoAck -= OnAbysslChallengeQueryTopDamageCompletedInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (m_playerContext != null)
		{
			result = m_playerContext.SendAbysslChallengeQueryTopDamageCompletedInfoReq(m_userId, m_levelId, m_isOldRank);
		}
		return result;
	}

	private void OnAbysslChallengeQueryTopDamageCompletedInfoAck(int p1, AbysslChallengeLevelCompletedInfo p2)
	{
		m_result = p1;
		CompletedInfo = p2;
		OnTransactionComplete();
	}
}
