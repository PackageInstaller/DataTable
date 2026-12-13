using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiHandbookRewardReceiveNetTask : NetWorkTaskBase<TaiWuXiShuaiHandbookRewardReceiveNetTask>
{
	private readonly int m_entryId;

	private readonly int m_xiShuaiNum;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiHandbookRewardReceiveNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_xiShuaiNum = _1;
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

	private void OnAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 == m_entryId && _1 == m_xiShuaiNum)
		{
			Result = _1;
			Rewards = _1;
			OnTransactionComplete();
		}
	}
}
