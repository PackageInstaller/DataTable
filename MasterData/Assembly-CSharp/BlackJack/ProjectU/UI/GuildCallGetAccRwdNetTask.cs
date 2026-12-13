using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildCallGetAccRwdNetTask : NetWorkTaskBase
{
	private int m_rwdStage;

	public GuildCallGetAccRwdNetTask(int _1)
	{
		m_rwdStage = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGuildConveneReceiveContributionRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildConveneReceiveContributionRewardAck -= OnAck;
		}
	}

	protected void OnAck(int _1, int _1, List<BagItem> _1)
	{
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGuildConveneReceiveContributionRewardReq(m_rwdStage);
	}
}
