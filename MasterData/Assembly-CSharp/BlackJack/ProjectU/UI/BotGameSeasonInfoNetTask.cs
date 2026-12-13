using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameSeasonInfoNetTask : NetWorkTaskBase<BotGameSeasonInfoNetTask>
{
	public BotGameSeasonRedisInfo SeasonInfo { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetSeasonReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetSeasonAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameGetSeasonAck -= OnAck;
	}

	private void OnAck(int _1, BotGameSeasonRedisInfo _1)
	{
		Result = _1;
		SeasonInfo = _1;
		OnTransactionComplete();
	}
}
