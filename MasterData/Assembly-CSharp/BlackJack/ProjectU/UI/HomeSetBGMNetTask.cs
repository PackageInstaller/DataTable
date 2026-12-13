using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HomeSetBGMNetTask : NetWorkTaskBase
{
	private int m_bgmId;

	public HomeSetBGMNetTask(int _1)
	{
		m_bgmId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnSetHomeBgmSongAck += OnSetHomeBgmSongAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSetHomeBgmSongAck -= OnSetHomeBgmSongAck;
		}
	}

	protected void OnSetHomeBgmSongAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSetHomeBgmSongReq(m_bgmId);
	}
}
