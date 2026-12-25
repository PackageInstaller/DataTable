using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameGetExpectedIncomeNetTask : NetWorkTaskBase<SimulationGameGetExpectedIncomeNetTask>
{
	public int EntryId { get; private set; }

	public int ExpectedIncome { get; private set; }

	public SimulationGameGetExpectedIncomeNetTask(int p1)
	{
		EntryId = p1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameGetExpectedIncomeAck += OnSimulationGameGetExpectedIncomeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameGetExpectedIncomeAck -= OnSimulationGameGetExpectedIncomeAck;
	}

	private void OnSimulationGameGetExpectedIncomeAck(int p1, int p2, int p3)
	{
		Result = p1;
		ExpectedIncome = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameGetExpectedIncomeReq(EntryId);
	}
}
