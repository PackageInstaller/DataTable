using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameGetMissionRewardNetTask : NetWorkTaskBase<BotGameGetMissionRewardNetTask>
{
	private int m_missionId;

	public List<BagItem> RewardItems { get; private set; }

	public BotGameGetMissionRewardNetTask(int p1)
	{
		m_missionId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetMissionRewardReq(m_missionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetMissionRewardAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameGetMissionRewardAck -= OnNetAck;
	}

	private void OnNetAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2 ?? new List<BagItem>();
		OnTransactionComplete();
	}
}
