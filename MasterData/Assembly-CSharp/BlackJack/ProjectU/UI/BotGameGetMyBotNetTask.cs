using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameGetMyBotNetTask : NetWorkTaskBase<BotGameGetMyBotNetTask>
{
	protected override bool IsAutoShowErrorCode => false;

	public BotGameBottedInfo BottedInfo { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetMyBotInfoReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetMyBotInfoAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameGetMyBotInfoAck -= OnNetAck;
	}

	private void OnNetAck(int _1, BotGameBottedInfo _1)
	{
		Result = _1;
		BottedInfo = _1;
		OnTransactionComplete();
	}
}
