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

	public XiyouStartGameReqNetwork(int p1, int p2, int p3, int p4)
	{
		m_gameId = p1;
		m_monsterRefinerId = p2;
		m_initRelicId = p3;
		m_difficultyId = p4;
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

	private void OnAck(int p1, XiyouGameInfo p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
