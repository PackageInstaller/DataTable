using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiHandbookRewardReceiveNetTask : NetWorkTaskBase<TaiWuXiShuaiHandbookRewardReceiveNetTask>
{
	private readonly int m_entryId;

	private readonly int m_xiShuaiNum;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiHandbookRewardReceiveNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_xiShuaiNum = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiHandbookRewardReceiveReq(m_entryId, m_xiShuaiNum);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiHandbookRewardReceiveAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiHandbookRewardReceiveAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p2 == m_entryId && p3 == m_xiShuaiNum)
		{
			Result = p1;
			Rewards = p4;
			OnTransactionComplete();
		}
	}
}
