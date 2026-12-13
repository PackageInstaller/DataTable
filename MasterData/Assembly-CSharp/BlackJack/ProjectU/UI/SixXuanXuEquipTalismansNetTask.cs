using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuEquipTalismansNetTask : NetWorkTaskBase<SixXuanXuEquipTalismansNetTask>
{
	private readonly int m_entryId;

	private readonly List<int> m_talismanIds;

	public SixXuanXuEquipTalismansNetTask(int _1, IEnumerable<int> _1)
	{
		m_entryId = _1;
		m_talismanIds = ((_1 == null) ? new List<int>() : new List<int>(_1));
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuEquipTalismansAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuEquipTalismansAck -= OnAck;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSixXuanXuEquipTalismansReq(m_entryId, m_talismanIds);
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
