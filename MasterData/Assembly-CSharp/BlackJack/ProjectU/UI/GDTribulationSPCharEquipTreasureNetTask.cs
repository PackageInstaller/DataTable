using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSPCharEquipTreasureNetTask : NetWorkTaskBase
{
	private int m_entryId;

	private int m_charId;

	private int m_treasureId;

	private bool m_isEquip;

	public GDTribulationSPCharEquipTreasureNetTask(int p1, int p2, int p3, bool p4)
	{
		m_entryId = p1;
		m_charId = p2;
		m_treasureId = p3;
		m_isEquip = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGDTribulationSPCharEquipTreasureAck += OnGDTribulationSPCharEquipTreasureAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGDTribulationSPCharEquipTreasureAck -= OnGDTribulationSPCharEquipTreasureAck;
		}
	}

	protected void OnGDTribulationSPCharEquipTreasureAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGDTribulationSPCharEquipTreasureReq(m_entryId, m_charId, m_treasureId, m_isEquip);
	}
}
