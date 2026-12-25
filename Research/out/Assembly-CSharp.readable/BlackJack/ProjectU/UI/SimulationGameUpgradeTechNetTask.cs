using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameUpgradeTechNetTask : NetWorkTaskBase<SimulationGameUpgradeTechNetTask>
{
	public int EntryId { get; private set; }

	public int TechId { get; private set; }

	public SimulationGameUpgradeTechNetTask(int p1, int p2)
	{
		EntryId = p1;
		TechId = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameUpgradeTechAck += OnUpgradeTech;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameUpgradeTechAck -= OnUpgradeTech;
	}

	private void OnUpgradeTech(int p1, int p2, int p3)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameUpgradeTechReq(EntryId, TechId);
	}
}
