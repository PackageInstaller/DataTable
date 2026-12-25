using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipOneClickEnhanceNetTask : NetWorkTaskBase
{
	public int m_charId;

	public CharacterEquipType m_equipType;

	public int m_distLevel;

	public CharacterEquipOneClickEnhanceNetTask(int p1, CharacterEquipType p2, int p3)
	{
		m_charId = p1;
		m_equipType = p2;
		m_distLevel = p3;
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

	private void OnCharacterEquipEnhanceAck(int p1)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterEquipEnhanceOneClickReq(m_charId, (int)m_equipType, m_distLevel);
	}
}
