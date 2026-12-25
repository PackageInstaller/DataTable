using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulSuhunReqNetTask : NetWorkTaskBase<SoulSuhunReqNetTask>
{
	private List<long> m_selectedSoulInstanceIds;

	public SoulItemInfo NewSoulItem { get; private set; }

	public List<BagItem> OtherProduct { get; private set; }

	public bool m_isSlimMode { get; private set; }

	public List<int> LockedProperties { get; private set; }

	public SoulSuhunReqNetTask(List<long> p1, List<int> p2, bool p3)
	{
		m_selectedSoulInstanceIds = p1;
		LockedProperties = new List<int>();
		m_isSlimMode = p3;
		if (p2 != null)
		{
			LockedProperties.AddRange(p2);
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSoulSuhunReq(m_selectedSoulInstanceIds, LockedProperties, m_isSlimMode);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSoulSuhunAck += OnSoulSuhunAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSoulSuhunAck -= OnSoulSuhunAck;
	}

	private void OnSoulSuhunAck(int p1, BagItem p2, List<BagItem> p3)
	{
		Result = p1;
		NewSoulItem = p2 as SoulItemInfo;
		OtherProduct = p3;
		OnTransactionComplete();
	}
}
