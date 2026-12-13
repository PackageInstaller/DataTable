using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupSweepNetTask : NetWorkTaskBase<WuDaoCupSweepNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public int LevelId { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public WuDaoCupSweepNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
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

	private void OnAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		LevelId = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
