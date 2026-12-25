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

	public CharacterEquipEnchanteNetTask(int p1, long p2, bool p3 = true)
	{
		m_charId = p1;
		m_scrollInstanceId = p2;
		m_isRecycle = p3;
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

	private void OnCharacterEquipEnhanceAck(int p1, int p2, long p3, bool p4)
	{
		Result = p1;
		m_charId = p2;
		m_scrollInstanceId = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCharacterEquipEnchantment(m_charId, m_scrollInstanceId, m_isRecycle);
	}
}
