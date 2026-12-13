using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectedPeakArenaIndexSetNetTask : NetWorkTaskBase
{
	private int m_peakArenaIndex;

	public SelectedPeakArenaIndexSetNetTask(int _1)
	{
		m_peakArenaIndex = _1;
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

	protected void OnPetSetAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
