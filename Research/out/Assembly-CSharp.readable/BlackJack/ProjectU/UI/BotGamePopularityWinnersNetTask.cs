using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGamePopularityWinnersNetTask : NetWorkTaskBase
{
	private readonly int m_gameModeType;

	public List<BotGamePopularityWinnerInfo> Winners { get; private set; }

	public BotGamePopularityWinnersNetTask(int p1)
	{
		m_gameModeType = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetPopularityWinnersReq(m_gameModeType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetPopularityWinnersAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnBotGameGetPopularityWinnersAck -= OnNetAck;
		base.UnregisterNetworkEvent();
	}

	private void OnNetAck(int p1, int p2, List<BotGamePopularityWinnerInfo> p3)
	{
		if (p2 == m_gameModeType)
		{
			Result = p1;
			Winners = p3;
			OnTransactionComplete();
		}
	}
}
