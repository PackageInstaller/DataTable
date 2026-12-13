using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class XiyouStartGameReqNetwork : NetWorkTaskBase
{
	private int m_gameId;

	private int m_monsterRefinerId;

	private int m_initRelicId;

	private int m_difficultyId;

	public XiyouStartGameReqNetwork(int _1, int _1, int _1, int _1)
	{
		m_gameId = _1;
		m_monsterRefinerId = _1;
		m_initRelicId = _1;
		m_difficultyId = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendXiyouStartGameReq(m_gameId, m_monsterRefinerId, m_initRelicId, m_difficultyId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnXiyouStartGameAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnXiyouStartGameAck -= OnAck;
		}
	}

	private void OnAck(int _1, XiyouGameInfo _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
