using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateGameEndNetTask : NetWorkTaskBase
{
	public TearlessGateFinishStatInfo m_stateInfo;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateGameFinishAck += OnTearlessGateGameFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateGameFinishAck -= OnTearlessGateGameFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateGameFinishReq();
	}

	private void OnTearlessGateGameFinishAck(int _1, TearlessGateFinishStatInfo _1)
	{
		Result = _1;
		m_stateInfo = _1;
		OnTransactionComplete();
	}
}
