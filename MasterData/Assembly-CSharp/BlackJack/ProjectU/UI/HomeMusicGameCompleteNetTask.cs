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

	public HomeMusicGameCompleteNetTask(MusicGameSongPlayResult _1)
	{
		m_reqData = _1;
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

	protected void OnHomeMusicSongCompletedAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		ResponseBagItems = _1 ?? new List<BagItem>();
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeMusicSongCompletedReq(m_reqData);
	}
}
