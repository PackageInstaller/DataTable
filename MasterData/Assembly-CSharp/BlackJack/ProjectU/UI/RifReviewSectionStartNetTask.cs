using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class RifReviewSectionStartNetTask : NetWorkTaskBase
{
	private int m_sectionId;

	private BattleBeginInfo m_battleBeginInfo;

	public RifReviewSectionStartNetTask(int _1)
	{
		m_sectionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftReviewStartAck += OnRiftSectionStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftReviewStartAck -= OnRiftSectionStartAck;
		}
	}

	private void OnRiftSectionStartAck(int _1, int _1)
	{
		Result = _1;
		m_sectionId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftReviewSectionStartReq(m_sectionId);
	}
}
