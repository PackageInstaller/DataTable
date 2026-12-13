using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WordsAuspiciousGiveWordNetTask : NetWorkTaskBase
{
	private string m_friendUserId;

	private int m_wordId;

	public int m_gainId;

	public List<BagItem> m_rewardItems = new List<BagItem>();

	public WordsAuspiciousGiveWordNetTask(string _1, int _1)
	{
		m_friendUserId = _1;
		m_wordId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWordsAuspiciousGiveWordAck += OnWordsAuspiciousGiveWordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWordsAuspiciousGiveWordAck -= OnWordsAuspiciousGiveWordAck;
		}
	}

	protected void OnWordsAuspiciousGiveWordAck(int _1, string _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_friendUserId = _1;
		m_wordId = _1;
		m_gainId = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousGiveWordReq(m_friendUserId, m_wordId);
	}
}
