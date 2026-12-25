using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WordsAuspiciousFillWordNetTask : NetWorkTaskBase
{
	private CoupletsScrollType m_coupletsScroll;

	private int m_wordIndex;

	private int m_wordId;

	public WordsAuspiciousFillWordNetTask(CoupletsScrollType p1, int p2, int p3)
	{
		m_wordId = p2;
		m_coupletsScroll = p1;
		m_wordIndex = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWordsAuspiciousFillWordAck += OnWordsAuspiciousFillWordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWordsAuspiciousFillWordAck -= OnWordsAuspiciousFillWordAck;
		}
	}

	protected void OnWordsAuspiciousFillWordAck(int p1, CoupletsScrollType p2, int p3, int p4)
	{
		Result = p1;
		m_wordId = p3;
		m_coupletsScroll = p2;
		m_wordIndex = p4;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousFillWordReq(m_coupletsScroll, m_wordId, m_wordIndex);
	}
}
