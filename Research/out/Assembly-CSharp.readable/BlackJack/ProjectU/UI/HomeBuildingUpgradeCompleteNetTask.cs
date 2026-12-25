using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingUpgradeCompleteNetTask : NetWorkTaskBase
{
	private int m_buildingId;

	public HomeBuildingUpgradeCompleteNetTask(int p1)
	{
		m_buildingId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeBuildingUpgradeCompleteAck += OnHomeBuildingUpgradeCompleteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeBuildingUpgradeCompleteAck -= OnHomeBuildingUpgradeCompleteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeBuildingUpgradeCompleteReq(m_buildingId);
	}

	private void OnHomeBuildingUpgradeCompleteAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
