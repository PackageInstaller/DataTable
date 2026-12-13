using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipEnchanteNetTask : NetWorkTaskBase
{
	private int m_charId;

	private long m_scrollInstanceId;

	private bool m_isRecycle;

	public long ScrollInstanceId => m_scrollInstanceId;

	public bool IsRecycle => m_isRecycle;

	public List<CommonPropertyInfo> Properties => null;

	public CharacterEquipEnchanteNetTask(int _1, long _1, bool _1 = true)
	{
		m_charId = _1;
		m_scrollInstanceId = _1;
		m_isRecycle = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterEquipEnchantmentAck += OnCharacterEquipEnhanceAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterEquipEnchantmentAck -= OnCharacterEquipEnhanceAck;
		}
	}

	private void OnCharacterEquipEnhanceAck(int _1, int _1, long _1, bool _1)
	{
		Result = _1;
		m_charId = _1;
		m_scrollInstanceId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterEquipEnchantment(m_charId, m_scrollInstanceId, m_isRecycle);
	}
}
