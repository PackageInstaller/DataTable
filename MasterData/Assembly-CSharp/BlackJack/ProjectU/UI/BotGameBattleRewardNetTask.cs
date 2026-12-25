using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleRewardNetTask : NetWorkTaskBase<BotGameBattleRewardNetTask>
{
	private int m_rewardScore;

	public List<BagItem> BattleRewards { get; private set; } = new List<BagItem>();

	public BotGameBattleRewardNetTask(int p1)
	{
		m_rewardScore = p1;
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

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		BattleRewards.Clear();
		if (p2 != null)
		{
			BattleRewards.AddRange(p2);
		}
		OnTransactionComplete();
	}
}
