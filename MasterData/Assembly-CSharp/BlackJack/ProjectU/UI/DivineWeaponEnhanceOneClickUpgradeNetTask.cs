using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponEnhanceOneClickUpgradeNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_index;

	private int m_level;

	private DivineWeaponEnhanceGroupType m_groupType;

	public DivineWeaponEnhanceOneClickUpgradeNetTask(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
		: base(10f, true, false)
	{
		m_charId = _1;
		m_groupType = _1;
		m_index = _1;
		m_level = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnDivineWeaponEnhanceOneClickUpgradeAck += OnDivineWeaponEnhance;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnDivineWeaponEnhanceOneClickUpgradeAck -= OnDivineWeaponEnhance;
		}
	}

	protected void OnDivineWeaponEnhance(int _1, int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_groupType = _1;
		m_index = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponEnhanceOneClickUpgradeReq(m_charId, m_groupType, m_index, m_level);
	}
}
