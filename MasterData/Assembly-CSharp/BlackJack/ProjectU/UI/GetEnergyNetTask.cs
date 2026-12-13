using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class GetEnergyNetTask : ProjectUNetWorkTansactionTask
{
	private int m_energy;

	public int energy => m_energy;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnGetEnergyAck += OnGetEnergyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnGetEnergyAck -= OnGetEnergyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendGetEnergyReq();
		}
		return result;
	}

	private void OnGetEnergyAck(int _1, int _1)
	{
		m_result = _1;
		m_energy = _1;
		OnTransactionComplete();
	}
}
