using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUpAbandonNetTask : NetWorkTaskBase
{
	private int m_chrID;

	private int m_slotID;

	public StarCrystalUpAbandonNetTask(int _1, int _1)
	{
		m_chrID = _1;
		m_slotID = _1;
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

	private void OnCharacterStarCrystalCondenseDrop(int _1, int _1, int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterStarCrystalDropReq(m_chrID, m_slotID);
	}
}
