using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameGetMissionRewardNetTask : NetWorkTaskBase<BotGameGetMissionRewardNetTask>
{
	private int m_missionId;

	public List<BagItem> RewardItems { get; private set; }

	public BotGameGetMissionRewardNetTask(int _1)
	{
		m_missionId = _1;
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

	private void OnNetAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1 ?? new List<BagItem>();
		OnTransactionComplete();
	}
}
