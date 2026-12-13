using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WordsAuspiciousConfirmWordNetTask : NetWorkTaskBase
{
	public List<int> m_wordList = new List<int>();

	public List<BagItem> m_rewardItems = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWordsAuspiciousConfirmWordAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWordsAuspiciousConfirmWordAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, List<int> _1, List<BagItem> _1)
	{
		Result = _1;
		m_wordList = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousConfirmWordReq();
	}
}
