using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameAssignActorNetTask : NetWorkTaskBase<SimulationGameAssignActorNetTask>
{
	public int EntryId { get; private set; }

	public int TitleId { get; private set; }

	public List<int> ActorIds { get; private set; }

	public bool BAdd { get; private set; }

	public SimulationGameAssignActorNetTask(int p1, int p2, List<int> p3, bool p4)
	{
		EntryId = p1;
		TitleId = p2;
		ActorIds = p3;
		BAdd = p4;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameAssignActorAck += OnAssignActor;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameAssignActorAck -= OnAssignActor;
	}

	private void OnAssignActor(int p1, int p2, int p3)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameAssignActorReq(EntryId, TitleId, ActorIds, BAdd);
	}
}
