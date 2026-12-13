using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenSelectCardNetTask : NetWorkTaskBase<SouShenSelectCardNetTask>
{
	private readonly int m_cardPoolId;

	private readonly int m_drawCount;

	public SouShenCardPoolInfo PoolInfo { get; private set; }

	public int CardNum { get; private set; }

	public List<int> CardIds { get; private set; }

	public List<int> DecomposeCardIds { get; private set; }

	public int DecomposeItemNum { get; private set; }

	public SouShenSelectCardNetTask(int _1, int _1 = 1)
	{
		m_cardPoolId = _1;
		m_drawCount = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenSelectCardReq(m_cardPoolId, m_drawCount);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenSouShenSelectCardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenSouShenSelectCardAck -= OnAck;
	}

	private void OnAck(int _1, SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		Result = _1;
		PoolInfo = _1;
		CardNum = _1;
		CardIds = _1;
		DecomposeCardIds = _1;
		DecomposeItemNum = _1;
		OnTransactionComplete();
	}
}
