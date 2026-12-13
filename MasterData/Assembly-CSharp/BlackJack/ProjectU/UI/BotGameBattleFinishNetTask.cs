using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleFinishNetTask : NetWorkTaskBase<BotGameBattleFinishNetTask>
{
	private BattleRecord m_battleRecord;

	public BotGameBattleDisplayInfo BattleDisplayInfo { get; private set; }

	public BotGameBattleFinishNetTask(BattleRecord _1)
	{
		m_battleRecord = _1;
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

	private void OnAck(int _1, BotGameBattleDisplayInfo _1)
	{
		Result = _1;
		BattleDisplayInfo = _1;
		OnTransactionComplete();
	}
}
