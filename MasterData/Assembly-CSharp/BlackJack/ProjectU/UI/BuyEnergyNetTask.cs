using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuyEnergyNetTask : NetWorkTaskBase
{
	public BuyEnergyNetTask()
	{
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyEnergy += OnBuyEnergyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuyEnergy -= OnBuyEnergyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuyEnergy();
	}

	protected void OnBuyEnergyAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
