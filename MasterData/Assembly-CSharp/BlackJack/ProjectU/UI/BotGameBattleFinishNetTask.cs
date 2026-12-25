using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleFinishNetTask : NetWorkTaskBase<BotGameBattleFinishNetTask>
{
	private BattleRecord m_battleRecord;

	public BotGameBattleDisplayInfo BattleDisplayInfo { get; private set; }

	public BotGameBattleFinishNetTask(BattleRecord p1)
	{
		m_battleRecord = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameBattleFinishReq(m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleFinishAck -= OnAck;
	}

	private void OnAck(int p1, BotGameBattleDisplayInfo p2)
	{
		Result = p1;
		BattleDisplayInfo = p2;
		OnTransactionComplete();
	}
}
