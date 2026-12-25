using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ChangeCampNetTask : NetWorkTaskBase
{
	private int m_campId;

	private int m_musicId;

	private bool m_isMusicRequest;

	public ChangeCampNetTask(int p1)
	{
		m_campId = p1;
		m_isMusicRequest = false;
	}

	public ChangeCampNetTask(int p1, bool p2)
	{
		m_musicId = p1;
		m_isMusicRequest = p2;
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

	protected void OnItemUserAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected void OnCampMusicSelectAck(int p1, int p2)
	{
		if (p2 == m_musicId)
		{
			Result = p1;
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
