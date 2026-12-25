using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuEquipTalismansNetTask : NetWorkTaskBase<SixXuanXuEquipTalismansNetTask>
{
	private readonly int m_entryId;

	private readonly List<int> m_talismanIds;

	public SixXuanXuEquipTalismansNetTask(int p1, IEnumerable<int> p2)
	{
		m_entryId = p1;
		m_talismanIds = ((p2 == null) ? new List<int>() : new List<int>(p2));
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
