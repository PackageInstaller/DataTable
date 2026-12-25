using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleCompletedInfoQueryNetTask : NetWorkTaskBase<CTriditionalStyleCompletedInfoQueryNetTask>
{
	private string m_userId;

	private int m_entryId;

	public CTriditionalStyleCompletedInfo CompletedInfo { get; private set; }

	public CTriditionalStyleCompletedInfoQueryNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_entryId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnCTriditionalStyleRecordGetAck += OnCTriditionalStyleQueryTopDamageCompletedInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (m_playerContext != null)
		{
			m_playerContext.EventOnCTriditionalStyleRecordGetAck -= OnCTriditionalStyleQueryTopDamageCompletedInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (m_playerContext != null)
		{
			result = m_playerContext.SendCTriditionalStyleRecordGetReq(m_userId, m_entryId);
		}
		return result;
	}

	private void OnCTriditionalStyleQueryTopDamageCompletedInfoAck(int p1, CTriditionalStyleCompletedInfo p2)
	{
		m_result = p1;
		CompletedInfo = p2;
		OnTransactionComplete();
	}
}
