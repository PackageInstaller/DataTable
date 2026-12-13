using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RotaryTableDiceRollReqNetTask : RotaryTableNetTaskBase<RotaryTableDiceRollReqNetTask>
{
	private bool m_isAutoShowErrorCode = true;

	private int m_activityId;

	private bool m_isTen;

	public bool isTen { get; private set; }

	public bool isLucky { get; private set; }

	public int stopSlot { get; private set; }

	public int rollNum { get; private set; }

	public List<BagItem> rewardItems { get; private set; }

	protected override bool IsAutoShowErrorCode => m_isAutoShowErrorCode;

	public RotaryTableDiceRollReqNetTask(int _1, bool _1, bool _1 = true)
	{
		m_isAutoShowErrorCode = _1;
		m_autoRetry = false;
		m_activityId = _1;
		m_isTen = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendDiceRollReq(m_activityId, m_isTen);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnReceiveDiceRollAck += OnReceiveDiceRollAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnReceiveDiceRollAck -= OnReceiveDiceRollAck;
	}

	private void OnReceiveDiceRollAck(int _1, bool _1, bool _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		isTen = _1;
		isLucky = _1;
		stopSlot = _1;
		rollNum = _1;
		rewardItems = _1;
		OnTransactionComplete();
	}
}
