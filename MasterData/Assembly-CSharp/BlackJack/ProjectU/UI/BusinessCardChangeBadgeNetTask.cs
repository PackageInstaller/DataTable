using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BusinessCardChangeBadgeNetTask : NetWorkTaskBase
{
	public int BadgeId { get; private set; }

	public int Index { get; private set; }

	public BusinessCardChangeBadgeNetTask(int _1, int _1)
	{
		BadgeId = _1;
		Index = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EvenOnChangeEquipBadgeAck += OnBusinessCardSetDisplayCharacterAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EvenOnChangeEquipBadgeAck -= OnBusinessCardSetDisplayCharacterAck;
		}
	}

	protected void OnBusinessCardSetDisplayCharacterAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendChangeEquipBadgeReq(BadgeId, Index);
	}
}
