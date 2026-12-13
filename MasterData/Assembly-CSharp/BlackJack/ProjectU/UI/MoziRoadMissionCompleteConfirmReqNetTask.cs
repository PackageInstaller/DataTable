using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class MoziRoadMissionCompleteConfirmReqNetTask : MoziRoadNetTaskBase<MoziRoadMissionCompleteConfirmReqNetTask>
{
	private readonly int m_missionId;

	public List<BagItem> Rewards { get; private set; }

	public ILBGamePlayerProcessingMissionBase MissionInfo { get; private set; }

	public MoziRoadMissionCompleteConfirmReqNetTask(int _1)
	{
		m_missionId = _1;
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

	private void OnMissionCompletedConfirmAck(int _1, ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1, List<BagItem> _1, int _1)
	{
		Result = _1;
		MissionInfo = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
