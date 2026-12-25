using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameOperateNetTask : NetWorkTaskBase<SimulationGameOperateNetTask>
{
	public int EntryId { get; private set; }

	public SimulationGameOperateInfo OperateInfo { get; private set; }

	public SimulationGameOperateNetTask(int p1)
	{
		EntryId = p1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameOperateAck += OnOperate;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSimulationGameOperateAck -= OnOperate;
	}

	private void OnOperate(int p1, int p2, SimulationGameOperateInfo p3)
	{
		Result = p1;
		EntryId = p2;
		OperateInfo = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameOperateReq(EntryId);
	}
}
