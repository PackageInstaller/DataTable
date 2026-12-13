using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleExtCompletedInfoQueryNetTask : NetWorkTaskBase<CTriditionalStyleExtCompletedInfoQueryNetTask>
{
	private string m_userId;

	private int m_entryId;

	private int m_heroCount;

	public CTriditionalStyleExtCompletedInfo CompletedInfo { get; private set; }

	public CTriditionalStyleExtCompletedInfoQueryNetTask(string _1, int _1, int _1)
	{
		m_userId = _1;
		m_entryId = _1;
		m_heroCount = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnCTriditionalStyleExtRecordGetAck += OnCTriditionalStyleQueryTopDamageCompletedInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnCTriditionalStyleExtRecordGetAck -= OnCTriditionalStyleQueryTopDamageCompletedInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (m_playerContext != null)
		{
			result = m_playerContext.SendCTriditionalStyleExtRecordGetReq(m_userId, m_entryId, m_heroCount);
		}
		return result;
	}

	private void OnCTriditionalStyleQueryTopDamageCompletedInfoAck(int _1, CTriditionalStyleExtCompletedInfo _1)
	{
		m_result = _1;
		CompletedInfo = _1;
		OnTransactionComplete();
	}
}
