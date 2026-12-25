using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponInlaySoulNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_slotIndex;

	private long m_soulInstanceId;

	public WeaponInlaySoulNetTask(int p1, int p2, long p3)
	{
		m_charId = p1;
		m_slotIndex = p2;
		m_soulInstanceId = p3;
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

	private void OnWeaponInlaySoul(int p1, int p2, int p3, long p4)
	{
		Result = p1;
		m_charId = p2;
		m_slotIndex = p3;
		m_soulInstanceId = p4;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWeaponInlaySoul(m_charId, m_slotIndex, m_soulInstanceId);
	}
}
