using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakArenaFlagSetNetTask : NetWorkTaskBase
{
	private PeakArenaFlag m_peakArenaFlag;

	public PeakArenaFlagSetNetTask(PeakArenaFlag p1)
	{
		m_peakArenaFlag = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOndPeakArenaFlagSetAck += OnPetSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOndPeakArenaFlagSetAck -= OnPetSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaFlagSetReq(m_peakArenaFlag);
	}

	protected void OnPetSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
