using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ReceiveWordsAuspiciousRewardNetTask : NetWorkTaskBase
{
	private int m_coupletesId;

	public List<BagItem> m_rewardItems = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWordsAuspiciousReceiveRewardAck += OnItemUserAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWordsAuspiciousReceiveRewardAck -= OnItemUserAck;
		}
	}

	protected void OnItemUserAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWordsAuspiciousReceiveRewardReq();
	}
}
