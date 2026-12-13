using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameReBattleFinishNetTask : NetWorkTaskBase<BotGameReBattleFinishNetTask>
{
	private readonly BattleRecord m_battleRecord;

	public BotGameReBattleFinishNetTask(BattleRecord _1)
	{
		m_battleRecord = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameBattleRewardFinishReq(m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleRewardFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleRewardFinishAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
