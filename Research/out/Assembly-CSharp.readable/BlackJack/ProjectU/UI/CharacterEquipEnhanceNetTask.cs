using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipEnhanceNetTask : NetWorkTaskBase
{
	private int m_charId;

	private CharacterEquipType m_equipType;

	public CharacterEquipEnhanceNetTask(int p1, CharacterEquipType p2)
	{
		m_charId = p1;
		m_equipType = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterEquipEnhanceAck += OnCharacterEquipEnhanceAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterEquipEnhanceAck -= OnCharacterEquipEnhanceAck;
		}
	}

	private void OnCharacterEquipEnhanceAck(int p1, int p2, CharacterEquipType p3)
	{
		Result = p1;
		m_charId = p2;
		m_equipType = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterEquipEnhance(m_charId, m_equipType);
	}
}
