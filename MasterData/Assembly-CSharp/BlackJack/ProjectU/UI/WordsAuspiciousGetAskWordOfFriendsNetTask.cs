using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WordsAuspiciousGetAskWordOfFriendsNetTask : NetWorkTaskBase
{
	public List<AskWordInfo> m_wordList = new List<AskWordInfo>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWordsAuspiciousGetAskWordOfFriendsAck += OnWordsAuspiciousGetAskWordOfFriends;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWordsAuspiciousGetAskWordOfFriendsAck -= OnWordsAuspiciousGetAskWordOfFriends;
		}
	}

	protected void OnWordsAuspiciousGetAskWordOfFriends(int _1, List<AskWordInfo> _1)
	{
		Result = _1;
		m_wordList = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousGetAskWordOfFriendsReq();
	}
}
