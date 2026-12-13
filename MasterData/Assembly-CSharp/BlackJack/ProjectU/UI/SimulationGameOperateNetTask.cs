using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameOperateNetTask : NetWorkTaskBase<SimulationGameOperateNetTask>
{
	public int EntryId { get; private set; }

	public SimulationGameOperateInfo OperateInfo { get; private set; }

	public SimulationGameOperateNetTask(int _1)
	{
		EntryId = _1;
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

	private void OnOperate(int _1, int _1, SimulationGameOperateInfo _1)
	{
		Result = _1;
		EntryId = _1;
		OperateInfo = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendSimulationGameOperateReq(EntryId);
	}
}
