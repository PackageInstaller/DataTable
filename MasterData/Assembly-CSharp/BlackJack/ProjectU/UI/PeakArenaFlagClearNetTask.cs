using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakArenaFlagClearNetTask : NetWorkTaskBase
{
	private PeakArenaFlag m_peakArenaFlag;

	public PeakArenaFlagClearNetTask(PeakArenaFlag _1)
	{
		m_peakArenaFlag = _1;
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
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaFlagClearReq(m_peakArenaFlag);
	}

	protected void OnPetSetAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
