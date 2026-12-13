using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSPCharEquipTreasureNetTask : NetWorkTaskBase
{
	private int m_entryId;

	private int m_charId;

	private int m_treasureId;

	private bool m_isEquip;

	public GDTribulationSPCharEquipTreasureNetTask(int _1, int _1, int _1, bool _1)
	{
		m_entryId = _1;
		m_charId = _1;
		m_treasureId = _1;
		m_isEquip = _1;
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

	protected void OnGDTribulationSPCharEquipTreasureAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGDTribulationSPCharEquipTreasureReq(m_entryId, m_charId, m_treasureId, m_isEquip);
	}
}
