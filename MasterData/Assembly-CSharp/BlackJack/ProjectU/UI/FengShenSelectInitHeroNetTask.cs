using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectInitHeroNetTask : NetWorkTaskBase<FengShenSelectInitHeroNetTask>
{
	private int m_roundId;

	private int m_chiefId;

	public FengShenSelectInitHeroNetTask(int p1, int p2)
	{
		m_roundId = p1;
		m_chiefId = p2;
	}

	protected override bool StartNetWorking()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		return base.StartNetWorking() & projectUPlayerContext.SendFengShenStartRoundReq(m_roundId, m_chiefId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenStartRoundAck += OnEventFengShenStartRound;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFengShenStartRoundAck -= OnEventFengShenStartRound;
		}
	}

	private void OnEventFengShenStartRound(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
