using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingUpgradeCancelNetTask : NetWorkTaskBase
{
	private int m_buildingId;

	public HomeBuildingUpgradeCancelNetTask(int _1)
	{
		m_buildingId = _1;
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

	private void OnHomeBuildingUpgradeCancelAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
