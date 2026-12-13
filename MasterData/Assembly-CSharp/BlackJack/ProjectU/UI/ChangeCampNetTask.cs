using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeCampNetTask : NetWorkTaskBase
{
	private int m_campId;

	private int m_musicId;

	private bool m_isMusicRequest;

	public ChangeCampNetTask(int _1)
	{
		m_campId = _1;
		m_isMusicRequest = false;
	}

	public ChangeCampNetTask(int _1, bool _1)
	{
		m_musicId = _1;
		m_isMusicRequest = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_isMusicRequest)
		{
			projectUPlayerContext.EventOnCampMusicSelectAck += OnCampMusicSelectAck;
		}
		else
		{
			projectUPlayerContext.EventOnCampSelect += OnItemUserAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			if (m_isMusicRequest)
			{
				projectUPlayerContext.EventOnCampMusicSelectAck -= OnCampMusicSelectAck;
			}
			else
			{
				projectUPlayerContext.EventOnCampSelect -= OnItemUserAck;
			}
		}
	}

	protected void OnItemUserAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected void OnCampMusicSelectAck(int _1, int _1)
	{
		if (_1 == m_musicId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_isMusicRequest)
		{
			return projectUPlayerContext.SendCampMusicSelectReq(m_musicId);
		}
		return projectUPlayerContext.SendCampSelectReq(m_campId);
	}
}
