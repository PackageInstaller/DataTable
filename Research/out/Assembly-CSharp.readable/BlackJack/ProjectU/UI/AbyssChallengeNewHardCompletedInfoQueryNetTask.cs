using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeNewHardCompletedInfoQueryNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_param;

	public AbysslChallengeNewHardCompletedInfo CompletedInfo { get; private set; }

	public AbyssChallengeNewHardCompletedInfoQueryNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_param = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbysslChallengeNewHardTopDamageCompletedInfoAck += OnAbysslChallengeQueryTopDamageCompletedInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnAbysslChallengeNewHardTopDamageCompletedInfoAck -= OnAbysslChallengeQueryTopDamageCompletedInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (m_playerContext != null)
		{
			result = m_playerContext.SendAbysslChallengeNewHardTopDamageCompletedInfoReq(m_userId, m_param);
		}
		return result;
	}

	private void OnAbysslChallengeQueryTopDamageCompletedInfoAck(int p1, AbysslChallengeNewHardCompletedInfo p2)
	{
		m_result = p1;
		CompletedInfo = p2;
		OnTransactionComplete();
	}
}
