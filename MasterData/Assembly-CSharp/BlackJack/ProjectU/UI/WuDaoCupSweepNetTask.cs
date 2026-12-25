using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupSweepNetTask : NetWorkTaskBase<WuDaoCupSweepNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public int LevelId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public WuDaoCupSweepNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_levelId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendWuDaoCupSweepReq(m_entryId, m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupSweepAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupSweepAck -= OnAck;
	}

	private void OnAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		LevelId = p2;
		Rewards = p3;
		OnTransactionComplete();
	}
}
