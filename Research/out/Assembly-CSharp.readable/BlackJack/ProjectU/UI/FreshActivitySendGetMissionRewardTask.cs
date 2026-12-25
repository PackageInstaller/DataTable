using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FreshActivitySendGetMissionRewardTask : NetWorkTaskBase
{
	private int m_iMissionId;

	public FreshActivitySendGetMissionRewardTask(int p1)
	{
		m_iMissionId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnMissionCompletedConfirmAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnMissionCompletedConfirmAck -= OnAck;
		}
	}

	protected void OnAck(int p1, ILBGamePlayerProcessingMissionBase p2, List<BagItem> p3, List<BagItem> p4, int p5)
	{
		if (p2 == null)
		{
			Debug.LogError("Mission Miss");
		}
		if ((p2 != null && p2._0024Hje() == m_iMissionId) || p5 == m_iMissionId)
		{
			OnTransactionComplete();
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendMissionCompletedConfirmReq(m_iMissionId);
	}
}
