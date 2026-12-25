using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingUpgradeCancelNetTask : NetWorkTaskBase
{
	private int m_buildingId;

	public HomeBuildingUpgradeCancelNetTask(int p1)
	{
		m_buildingId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeBuildingUpgradeCancelAck += OnHomeBuildingUpgradeCancelAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeBuildingUpgradeCancelAck -= OnHomeBuildingUpgradeCancelAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeBuildingUpgradeCancelReq(m_buildingId);
	}

	private void OnHomeBuildingUpgradeCancelAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
