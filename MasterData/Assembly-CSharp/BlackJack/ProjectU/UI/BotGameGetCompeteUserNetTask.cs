using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameGetCompeteUserNetTask : NetWorkTaskBase<BotGameGetCompeteUserNetTask>
{
	public BotGameCompeteInfo CompeteUserInfo { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetCompeteUsersReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetCompeteUsersAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameGetCompeteUsersAck -= OnNetAck;
	}

	private void OnNetAck(int _1, BotGameCompeteInfo _1)
	{
		Result = _1;
		CompeteUserInfo = _1;
		OnTransactionComplete();
	}
}
