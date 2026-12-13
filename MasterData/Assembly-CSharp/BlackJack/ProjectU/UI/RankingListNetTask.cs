using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class RankingListNetTask : NetWorkTaskBase
{
	public int P1 { get; set; }

	public RankingListType RankingListType { get; private set; }

	public RankingListNetTask(RankingListType _1, int _1 = 0)
	{
		RankingListType = _1;
		P1 = _1;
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

	private void OnRankingListAck(int _1, RankingListType _1, int _1)
	{
		if (_1 == RankingListType && _1 == P1)
		{
			Result = _1;
			Stop();
		}
	}
}
