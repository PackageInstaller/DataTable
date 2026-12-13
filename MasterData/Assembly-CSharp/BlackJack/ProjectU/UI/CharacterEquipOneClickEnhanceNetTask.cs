using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipOneClickEnhanceNetTask : NetWorkTaskBase
{
	public int m_charId;

	public CharacterEquipType m_equipType;

	public int m_distLevel;

	public CharacterEquipOneClickEnhanceNetTask(int _1, CharacterEquipType _1, int _1)
	{
		m_charId = _1;
		m_equipType = _1;
		m_distLevel = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterEquipEnhanceOneClickAck += OnCharacterEquipEnhanceAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterEquipEnhanceOneClickAck -= OnCharacterEquipEnhanceAck;
		}
	}

	private void OnCharacterEquipEnhanceAck(int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterEquipEnhanceOneClickReq(m_charId, (int)m_equipType, m_distLevel);
	}
}
