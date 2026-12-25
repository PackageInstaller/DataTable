using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class LostRewardRetrievalNetTask : NetWorkTaskBase
{
	private readonly bool m_isPay;

	public List<BagItem> RewardItems { get; private set; }

	public LostRewardRetrievalNetTask(bool p1)
	{
		m_isPay = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerLostRewardRetrievalAck += OnCallBack;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerLostRewardRetrievalAck -= OnCallBack;
		}
	}

	private void OnCallBack(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPlayerLostRewardRetrievalReq(m_isPay);
	}
}
