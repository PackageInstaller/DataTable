using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipEnchantUnLoadNetTask : NetWorkTaskBase
{
	private int m_charId;

	private CharacterEquipType m_equiptp;

	public CharacterEquipEnchantUnLoadNetTask(int _1, CharacterEquipType _1)
	{
		m_charId = _1;
		m_equiptp = _1;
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

	private void OnCharacterEquipEnhanceUnLoadAck(int _1, int _1, CharacterEquipType _1)
	{
		Result = _1;
		m_charId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterTakeDownEquipJewelryReq(m_charId, m_equiptp);
	}
}
