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

	public WordsAuspiciousGiveWordNetTask(string p1, int p2)
	{
		m_friendUserId = p1;
		m_wordId = p2;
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

	protected void OnWordsAuspiciousGiveWordAck(int p1, string p2, int p3, int p4, List<BagItem> p5)
	{
		Result = p1;
		m_friendUserId = p2;
		m_wordId = p3;
		m_gainId = p4;
		m_rewardItems = p5;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousGiveWordReq(m_friendUserId, m_wordId);
	}
}
