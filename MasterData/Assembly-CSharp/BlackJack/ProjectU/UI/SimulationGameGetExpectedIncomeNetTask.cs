using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameGetExpectedIncomeNetTask : NetWorkTaskBase<SimulationGameGetExpectedIncomeNetTask>
{
	public int EntryId { get; private set; }

	public int ExpectedIncome { get; private set; }

	public SimulationGameGetExpectedIncomeNetTask(int _1)
	{
		EntryId = _1;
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

	private void OnSimulationGameGetExpectedIncomeAck(int _1, int _1, int _1)
	{
		Result = _1;
		ExpectedIncome = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameGetExpectedIncomeReq(EntryId);
	}
}
