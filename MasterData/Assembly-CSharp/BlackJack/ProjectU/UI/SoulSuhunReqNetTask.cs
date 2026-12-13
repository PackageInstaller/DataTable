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

	public SoulSuhunReqNetTask(List<long> _1, List<int> _1, bool _1)
	{
		m_selectedSoulInstanceIds = _1;
		LockedProperties = new List<int>();
		m_isSlimMode = _1;
		if (_1 != null)
		{
			LockedProperties.AddRange(_1);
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

	private void OnSoulSuhunAck(int _1, BagItem _1, List<BagItem> _1)
	{
		Result = _1;
		NewSoulItem = _1 as SoulItemInfo;
		OtherProduct = _1;
		OnTransactionComplete();
	}
}
