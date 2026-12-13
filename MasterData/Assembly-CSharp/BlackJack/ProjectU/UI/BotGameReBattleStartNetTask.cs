namespace BlackJack.ProjectU.UI;

public class BotGameReBattleStartNetTask : NetWorkTaskBase<BotGameReBattleStartNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameBattleRewardStartReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleRewardStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleRewardStartAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
