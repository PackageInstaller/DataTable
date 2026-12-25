using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipEnchantUnLoadNetTask : NetWorkTaskBase
{
	private int m_charId;

	private CharacterEquipType m_equiptp;

	public CharacterEquipEnchantUnLoadNetTask(int p1, CharacterEquipType p2)
	{
		m_charId = p1;
		m_equiptp = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTakeDownJewelryAck += OnCharacterEquipEnhanceUnLoadAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTakeDownJewelryAck -= OnCharacterEquipEnhanceUnLoadAck;
		}
	}

	private void OnCharacterEquipEnhanceUnLoadAck(int p1, int p2, CharacterEquipType p3)
	{
		Result = p1;
		m_charId = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterTakeDownEquipJewelryReq(m_charId, m_equiptp);
	}
}
