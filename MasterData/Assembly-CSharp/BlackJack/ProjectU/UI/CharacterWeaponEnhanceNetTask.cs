using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterWeaponEnhanceNetTask : NetWorkTaskBase
{
	private int m_charId;

	public int m_openSlotIndex;

	public int m_targetLevel;

	public int CharId => m_charId;

	public CharacterWeaponEnhanceNetTask(int _1, int _1)
		: base(10f, true, false)
	{
		m_charId = _1;
		m_targetLevel = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponEnhanceAck += OnWeaponEnhanceAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponEnhanceAck -= OnWeaponEnhanceAck;
		}
	}

	private void OnWeaponEnhanceAck(int _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_openSlotIndex = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendWeaponEnhance(m_charId, m_targetLevel);
	}
}
