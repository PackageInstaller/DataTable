using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class BattlePracticeInviteFlagNetTask : NetWorkTaskBase
{
	private bool m_accept;

	public BattlePracticeInviteFlagNetTask(bool _1)
	{
		m_accept = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSetArenaBattleInvationFlag += OnBattlePracticeDeclineAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSetArenaBattleInvationFlag -= OnBattlePracticeDeclineAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendArenaBattleInvitationFlagSetReq(m_accept);
	}

	protected void OnBattlePracticeDeclineAck(bool _1)
	{
		OnTransactionComplete();
	}
}
