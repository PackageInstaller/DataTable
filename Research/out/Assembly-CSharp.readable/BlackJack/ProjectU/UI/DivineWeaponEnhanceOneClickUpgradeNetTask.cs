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

	public DivineWeaponEnhanceOneClickUpgradeNetTask(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
		: base(10f, p2: true, p3: false)
	{
		m_charId = p1;
		m_groupType = p2;
		m_index = p3;
		m_level = p4;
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

	protected void OnDivineWeaponEnhance(int p1, int p2, DivineWeaponEnhanceGroupType p3, int p4, int p5)
	{
		Result = p1;
		m_charId = p2;
		m_groupType = p3;
		m_index = p4;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponEnhanceOneClickUpgradeReq(m_charId, m_groupType, m_index, m_level);
	}
}
