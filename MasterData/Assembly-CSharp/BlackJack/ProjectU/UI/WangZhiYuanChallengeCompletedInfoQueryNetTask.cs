using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanChallengeCompletedInfoQueryNetTask : NetWorkTaskBase<WangZhiYuanChallengeCompletedInfoQueryNetTask>
{
	private string m_userId;

	private int m_levelId;

	public AbyssReappearLevelCompletedInfo CompletedInfo { get; private set; }

	public WangZhiYuanChallengeCompletedInfoQueryNetTask(string _1, int _1)
	{
		m_userId = _1;
		m_levelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbyssReappearQueryTopDamageCompletedInfoAck += OnAbysslChallengeQueryTopDamageCompletedInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbyssReappearQueryTopDamageCompletedInfoAck -= OnAbysslChallengeQueryTopDamageCompletedInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (m_playerContext != null)
		{
			result = m_playerContext.SendAbyssReappearQueryTopDamageCompletedInfoReq(m_userId, m_levelId);
		}
		return result;
	}

	private void OnAbysslChallengeQueryTopDamageCompletedInfoAck(int _1, AbyssReappearLevelCompletedInfo _1)
	{
		m_result = _1;
		CompletedInfo = _1;
		OnTransactionComplete();
	}
}
