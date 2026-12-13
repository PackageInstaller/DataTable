using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WordsAuspiciousSetAskWordNetTask : NetWorkTaskBase
{
	private int m_wordId;

	public WordsAuspiciousSetAskWordNetTask(int _1)
	{
		m_wordId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWordsAuspiciousSetAskWordAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWordsAuspiciousSetAskWordAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, int _1)
	{
		Result = _1;
		m_wordId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousSetAskWordReq(m_wordId);
	}
}
