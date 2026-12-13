using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MissionCompletedAllConfirmReqNetTask : MissionNetTask
{
	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> NoviceSpeedRewards { get; private set; }

	public MissionType MissionType { get; private set; }

	public MissionCompletedAllConfirmReqNetTask(MissionType _1)
	{
		MissionType = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMissionCompletedAllConfirmReq(MissionType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMissionCompletedAllConfirmAck += OnMissionCompletedAllConfirmAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMissionCompletedAllConfirmAck -= OnMissionCompletedAllConfirmAck;
	}

	private void OnMissionCompletedAllConfirmAck(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		Rewards = _1;
		NoviceSpeedRewards = _1;
		OnMessageAck(_1);
	}
}
