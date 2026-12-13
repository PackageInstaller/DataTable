using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WordsAuspiciousFillWordNetTask : NetWorkTaskBase
{
	private CoupletsScrollType m_coupletsScroll;

	private int m_wordIndex;

	private int m_wordId;

	public WordsAuspiciousFillWordNetTask(CoupletsScrollType _1, int _1, int _1)
	{
		m_wordId = _1;
		m_coupletsScroll = _1;
		m_wordIndex = _1;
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

	protected void OnWordsAuspiciousFillWordAck(int _1, CoupletsScrollType _1, int _1, int _1)
	{
		Result = _1;
		m_wordId = _1;
		m_coupletsScroll = _1;
		m_wordIndex = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousFillWordReq(m_coupletsScroll, m_wordId, m_wordIndex);
	}
}
