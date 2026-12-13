using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUpReqNetTask : NetWorkTaskBase
{
	private int m_chrID;

	private int m_slotID;

	private int m_matID;

	public int m_randomCrystalID;

	public StarCrystalUpReqNetTask(int _1, int _1, int _1)
	{
		m_chrID = _1;
		m_slotID = _1;
		m_matID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCharacterStarCrystalCondenseAck += OnCharacterStarCrystalCondenseAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterStarCrystalCondenseAck -= OnCharacterStarCrystalCondenseAck;
		}
	}

	private void OnCharacterStarCrystalCondenseAck(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		Result = _1;
		m_randomCrystalID = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterStarCrystalCondenseReq(m_chrID, m_slotID, m_matID);
	}
}
