using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameRecruitActorNetTask : NetWorkTaskBase<SimulationGameRecruitActorNetTask>
{
	public int EntryId { get; private set; }

	public int NewActorId { get; private set; }

	public SimulationGameRecruitActorNetTask(int p1)
	{
		EntryId = p1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameRecruitActorAck += OnRecruitActor;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameRecruitActorAck -= OnRecruitActor;
	}

	private void OnRecruitActor(int p1, int p2, int p3)
	{
		Result = p1;
		NewActorId = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameRecruitActorReq(EntryId);
	}
}
