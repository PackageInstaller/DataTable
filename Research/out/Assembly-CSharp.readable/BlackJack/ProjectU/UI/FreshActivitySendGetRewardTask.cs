using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FreshActivitySendGetRewardTask : NetWorkTaskBase
{
	private int m_rwdStage;

	private int m_igrpId;

	public FreshActivitySendGetRewardTask(int p1, int p2)
	{
		m_rwdStage = p2;
		m_igrpId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnNoviceMissionReceiveRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnNoviceMissionReceiveRewardAck -= OnAck;
		}
	}

	protected void OnAck(int p1, List<BagItem> p2)
	{
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendNoviceMissionReceiveRewardReq(m_igrpId, m_rwdStage);
	}
}
