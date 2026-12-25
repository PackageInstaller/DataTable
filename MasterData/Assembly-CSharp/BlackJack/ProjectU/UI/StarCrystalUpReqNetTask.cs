using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUpReqNetTask : NetWorkTaskBase
{
	private int m_chrID;

	private int m_slotID;

	private int m_matID;

	public int m_randomCrystalID;

	public StarCrystalUpReqNetTask(int p1, int p2, int p3)
	{
		m_chrID = p1;
		m_slotID = p2;
		m_matID = p3;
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

	private void OnCharacterStarCrystalCondenseAck(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8)
	{
		Result = p1;
		m_randomCrystalID = p5;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterStarCrystalCondenseReq(m_chrID, m_slotID, m_matID);
	}
}
