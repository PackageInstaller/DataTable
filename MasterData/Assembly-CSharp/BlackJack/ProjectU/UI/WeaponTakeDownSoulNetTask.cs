using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponTakeDownSoulNetTask : NetWorkTaskBase
{
	private int m_charId;

	private long m_soulInstanceId;

	public WeaponTakeDownSoulNetTask(int p1, long p2)
	{
		m_charId = p1;
		m_soulInstanceId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponTakeDownAck += OnWeaponTakeDown;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeaponTakeDownAck -= OnWeaponTakeDown;
		}
	}

	private void OnWeaponTakeDown(int p1, int p2, long p3)
	{
		Result = p1;
		m_charId = p2;
		m_soulInstanceId = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWeaponTakeDownSoul(m_charId, m_soulInstanceId);
	}
}
