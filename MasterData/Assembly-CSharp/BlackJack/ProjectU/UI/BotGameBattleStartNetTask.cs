namespace BlackJack.ProjectU.UI;

public class BotGameBattleStartNetTask : NetWorkTaskBase<BotGameBattleStartNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameBattleStartReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleStartAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
