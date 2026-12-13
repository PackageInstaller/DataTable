using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeCompletedInfoQueryNetTask : ProjectUNetWorkTansactionTask
{
	private string m_userId;

	private int m_levelId;

	private bool m_isOldRank;

	public AbysslChallengeLevelCompletedInfo CompletedInfo { get; private set; }

	public AbyssChallengeCompletedInfoQueryNetTask(string _1, int _1, bool _1)
	{
		m_userId = _1;
		m_levelId = _1;
		m_isOldRank = _1;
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

	private void OnAbysslChallengeQueryTopDamageCompletedInfoAck(int _1, AbysslChallengeLevelCompletedInfo _1)
	{
		m_result = _1;
		CompletedInfo = _1;
		OnTransactionComplete();
	}
}
