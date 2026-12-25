using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HomeMusicGameCompleteNetTask : NetWorkTaskBase
{
	private MusicGameSongPlayResult m_reqData;

	public List<BagItem> ResponseBagItems { get; private set; }

	public HomeMusicGameCompleteNetTask(MusicGameSongPlayResult p1)
	{
		m_reqData = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnHomeMusicSongCompletedAck += OnHomeMusicSongCompletedAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeMusicSongCompletedAck -= OnHomeMusicSongCompletedAck;
		}
	}

	protected void OnHomeMusicSongCompletedAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		ResponseBagItems = p2 ?? new List<BagItem>();
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeMusicSongCompletedReq(m_reqData);
	}
}
