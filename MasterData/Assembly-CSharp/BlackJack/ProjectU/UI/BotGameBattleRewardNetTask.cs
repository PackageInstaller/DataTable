using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleRewardNetTask : NetWorkTaskBase<BotGameBattleRewardNetTask>
{
	private int m_rewardScore;

	public List<BagItem> BattleRewards { get; private set; } = new List<BagItem>();

	public BotGameBattleRewardNetTask(int _1)
	{
		m_rewardScore = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameBattleRewardGetReq(m_rewardScore);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleRewardGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameBattleRewardGetAck -= OnAck;
	}

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		BattleRewards.Clear();
		if (_1 != null)
		{
			BattleRewards.AddRange(_1);
		}
		OnTransactionComplete();
	}
}
