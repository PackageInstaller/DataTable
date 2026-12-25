using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class MissionCompletedConfirmReqNetTask : MissionNetTask
{
	private readonly int m_missionId;

	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> NoviceSpeedRewards { get; private set; }

	public ILBGamePlayerProcessingMissionBase MissionInfo { get; private set; }

	public int MissionId => m_missionId;

	public MissionCompletedConfirmReqNetTask(int p1)
	{
		m_missionId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMissionCompletedConfirmReq(m_missionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMissionCompletedConfirmAck += OnMissionCompletedConfirmAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMissionCompletedConfirmAck -= OnMissionCompletedConfirmAck;
	}

	private void OnMissionCompletedConfirmAck(int p1, ILBGamePlayerProcessingMissionBase p2, List<BagItem> p3, List<BagItem> p4, int p5)
	{
		if (m_missionId == p5)
		{
			MissionInfo = p2;
			Rewards = p3;
			NoviceSpeedRewards = p4;
			OnMessageAck(p1);
		}
	}
}
