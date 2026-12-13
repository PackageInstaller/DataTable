using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameAssignActorNetTask : NetWorkTaskBase<SimulationGameAssignActorNetTask>
{
	public int EntryId { get; private set; }

	public int TitleId { get; private set; }

	public List<int> ActorIds { get; private set; }

	public bool BAdd { get; private set; }

	public SimulationGameAssignActorNetTask(int _1, int _1, List<int> _1, bool _1)
	{
		EntryId = _1;
		TitleId = _1;
		ActorIds = _1;
		BAdd = _1;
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

	private void OnAssignActor(int _1, int _1, int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameAssignActorReq(EntryId, TitleId, ActorIds, BAdd);
	}
}
