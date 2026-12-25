using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleExtCompletedInfoQueryNetTask : NetWorkTaskBase<CTriditionalStyleExtCompletedInfoQueryNetTask>
{
	private string m_userId;

	private int m_entryId;

	private int m_heroCount;

	public CTriditionalStyleExtCompletedInfo CompletedInfo { get; private set; }

	public CTriditionalStyleExtCompletedInfoQueryNetTask(string p1, int p2, int p3)
	{
		m_userId = p1;
		m_entryId = p2;
		m_heroCount = p3;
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

	private void OnCTriditionalStyleQueryTopDamageCompletedInfoAck(int p1, CTriditionalStyleExtCompletedInfo p2)
	{
		m_result = p1;
		CompletedInfo = p2;
		OnTransactionComplete();
	}
}
