using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameRecruitActorNetTask : NetWorkTaskBase<SimulationGameRecruitActorNetTask>
{
	public int EntryId { get; private set; }

	public int NewActorId { get; private set; }

	public SimulationGameRecruitActorNetTask(int _1)
	{
		EntryId = _1;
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

	private void OnRecruitActor(int _1, int _1, int _1)
	{
		Result = _1;
		NewActorId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameRecruitActorReq(EntryId);
	}
}
