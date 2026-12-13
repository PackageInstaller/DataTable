using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponTakeDownSoulNetTask : NetWorkTaskBase
{
	private int m_charId;

	private long m_soulInstanceId;

	public WeaponTakeDownSoulNetTask(int _1, long _1)
	{
		m_charId = _1;
		m_soulInstanceId = _1;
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

	private void OnWeaponTakeDown(int _1, int _1, long _1)
	{
		Result = _1;
		m_charId = _1;
		m_soulInstanceId = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWeaponTakeDownSoul(m_charId, m_soulInstanceId);
	}
}
