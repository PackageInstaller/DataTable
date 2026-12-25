using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUpAbandonNetTask : NetWorkTaskBase
{
	private int m_chrID;

	private int m_slotID;

	public StarCrystalUpAbandonNetTask(int p1, int p2)
	{
		m_chrID = p1;
		m_slotID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCharacterStarCrystalDropAck += OnCharacterStarCrystalCondenseDrop;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterStarCrystalDropAck -= OnCharacterStarCrystalCondenseDrop;
		}
	}

	private void OnCharacterStarCrystalCondenseDrop(int p1, int p2, int p3)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterStarCrystalDropReq(m_chrID, m_slotID);
	}
}
