using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponEnhanceNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_index;

	private DivineWeaponEnhanceGroupType m_groupType;

	public DivineWeaponEnhanceNetTask(int p1, DivineWeaponEnhanceGroupType p2, int p3)
	{
		m_charId = p1;
		m_groupType = p2;
		m_index = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnDivineWeaponEnhance += OnDivineWeaponEnhance;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnDivineWeaponEnhance -= OnDivineWeaponEnhance;
		}
	}

	protected void OnDivineWeaponEnhance(int p1, int p2, DivineWeaponEnhanceGroupType p3, int p4)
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
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponEnhanceReq(m_charId, m_groupType, m_index);
	}
}
