using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterWeaponEnhanceNetTask : NetWorkTaskBase
{
	private int m_charId;

	public int m_openSlotIndex;

	public int m_targetLevel;

	public int CharId => m_charId;

	public CharacterWeaponEnhanceNetTask(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_charId = p1;
		m_targetLevel = p2;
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

	private void OnWeaponEnhanceAck(int p1, int p2, int p3)
	{
		Result = p1;
		m_charId = p2;
		m_openSlotIndex = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendWeaponEnhance(m_charId, m_targetLevel);
	}
}
