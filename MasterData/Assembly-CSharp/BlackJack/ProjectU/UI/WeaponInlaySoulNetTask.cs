using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponInlaySoulNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_slotIndex;

	private long m_soulInstanceId;

	public WeaponInlaySoulNetTask(int _1, int _1, long _1)
	{
		m_charId = _1;
		m_slotIndex = _1;
		m_soulInstanceId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponInlaySoulAck += OnWeaponInlaySoul;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponInlaySoulAck -= OnWeaponInlaySoul;
		}
	}

	private void OnWeaponInlaySoul(int _1, int _1, int _1, long _1)
	{
		Result = _1;
		m_charId = _1;
		m_slotIndex = _1;
		m_soulInstanceId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWeaponInlaySoul(m_charId, m_slotIndex, m_soulInstanceId);
	}
}
