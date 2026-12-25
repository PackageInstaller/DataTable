using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanChallengeCompletedInfoQueryNetTask : NetWorkTaskBase<WangZhiYuanChallengeCompletedInfoQueryNetTask>
{
	private string m_userId;

	private int m_levelId;

	public AbyssReappearLevelCompletedInfo CompletedInfo { get; private set; }

	public WangZhiYuanChallengeCompletedInfoQueryNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_levelId = p2;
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

	private void OnAbysslChallengeQueryTopDamageCompletedInfoAck(int p1, AbyssReappearLevelCompletedInfo p2)
	{
		m_result = p1;
		CompletedInfo = p2;
		OnTransactionComplete();
	}
}
