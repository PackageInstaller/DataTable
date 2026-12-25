using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUpConfirmNetTask : NetWorkTaskBase
{
	private int m_chrID;

	private int m_slotID;

	public StarCrystalUpConfirmNetTask(int p1, int p2)
	{
		m_chrID = p1;
		m_slotID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCharacterStarCrystalReplaceAck += OnCharacterStarCrystalCondenseReplacek;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterStarCrystalReplaceAck -= OnCharacterStarCrystalCondenseReplacek;
		}
	}

	private void OnCharacterStarCrystalCondenseReplacek(int p1, int p2, int p3, int p4)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterStarCrystalReplaceReq(m_chrID, m_slotID);
	}
}
