using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUpConfirmNetTask : NetWorkTaskBase
{
	private int m_chrID;

	private int m_slotID;

	public StarCrystalUpConfirmNetTask(int _1, int _1)
	{
		m_chrID = _1;
		m_slotID = _1;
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

	private void OnCharacterStarCrystalCondenseReplacek(int _1, int _1, int _1, int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterStarCrystalReplaceReq(m_chrID, m_slotID);
	}
}
