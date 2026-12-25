using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class RankingListNetTask : NetWorkTaskBase
{
	public int P1 { get; set; }

	public RankingListType RankingListType { get; private set; }

	public RankingListNetTask(RankingListType p1, int p2 = 0)
	{
		RankingListType = p1;
		P1 = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRankingListInfoQueryAck += OnRankingListAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRankingListInfoQueryAck -= OnRankingListAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendRankingListInfoQueryReq(RankingListType, P1);
		}
		return true;
	}

	private void OnRankingListAck(int p1, RankingListType p2, int p3)
	{
		if (p2 == RankingListType && p3 == P1)
		{
			Result = p1;
			Stop();
		}
	}
}
