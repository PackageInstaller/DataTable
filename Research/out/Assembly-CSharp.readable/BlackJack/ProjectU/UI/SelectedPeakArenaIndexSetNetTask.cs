using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectedPeakArenaIndexSetNetTask : NetWorkTaskBase
{
	private int m_peakArenaIndex;

	public SelectedPeakArenaIndexSetNetTask(int p1)
	{
		m_peakArenaIndex = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOndSelectedPeakArenaIndexSetAck += OnPetSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOndSelectedPeakArenaIndexSetAck -= OnPetSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSelectedPeakArenaIndexSetReq(m_peakArenaIndex);
	}

	protected void OnPetSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
