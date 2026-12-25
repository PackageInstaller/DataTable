using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PictureAlbumShareNetTask : NetWorkTaskBase
{
	private int m_id;

	public PictureAlbumShareNetTask(int p1)
	{
		m_id = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnPictureAlbumShareAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPictureAlbumShareAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPictureAlbumShareReq(m_id);
	}
}
