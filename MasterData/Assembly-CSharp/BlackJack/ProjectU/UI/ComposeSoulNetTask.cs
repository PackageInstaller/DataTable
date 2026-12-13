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

	public ComposeSoulNetTask(ConfigDataSoulRarityInfo _1, int _1)
	{
		m_soulRarityInfo = _1;
		m_soulCount = _1;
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

	private void OnComposeSouAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_soulId = _1;
		m_soulCount = _1;
		BagItem = _1;
		OnTransactionComplete();
	}
}
