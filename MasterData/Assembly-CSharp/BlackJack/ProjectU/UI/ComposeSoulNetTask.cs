using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ComposeSoulNetTask : NetWorkTaskBase
{
	private ConfigDataSoulRarityInfo m_soulRarityInfo;

	private int m_soulCount;

	private int m_soulId;

	public List<BagItem> BagItem { get; protected set; }

	public ComposeSoulNetTask(ConfigDataSoulRarityInfo p1, int p2)
	{
		m_soulRarityInfo = p1;
		m_soulCount = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnComposeSoul += OnComposeSouAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnComposeSoul -= OnComposeSouAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendComposeSoulReq(m_soulRarityInfo.Rarity, m_soulCount);
	}

	private void OnComposeSouAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		Result = p1;
		m_soulId = p2;
		m_soulCount = p3;
		BagItem = p4;
		OnTransactionComplete();
	}
}
