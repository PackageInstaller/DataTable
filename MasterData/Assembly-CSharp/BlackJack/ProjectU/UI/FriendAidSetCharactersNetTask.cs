using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class FriendAidSetCharactersNetTask : NetWorkTaskBase
{
	private List<int> m_charIdLst = new List<int>();

	public FriendAidSetCharactersNetTask(List<int> _1)
	{
		m_charIdLst.Clear();
		m_charIdLst.AddRange(_1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFriendAidSetCharactersAck += OnBattlePracticeDeclineAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAidSetCharactersAck -= OnBattlePracticeDeclineAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAidSetCharactersReq(m_charIdLst);
	}

	protected void OnBattlePracticeDeclineAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
