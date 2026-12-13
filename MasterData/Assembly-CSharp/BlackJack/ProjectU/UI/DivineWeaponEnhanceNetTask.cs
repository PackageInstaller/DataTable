using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponEnhanceNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_index;

	private DivineWeaponEnhanceGroupType m_groupType;

	public DivineWeaponEnhanceNetTask(int _1, DivineWeaponEnhanceGroupType _1, int _1)
	{
		m_charId = _1;
		m_groupType = _1;
		m_index = _1;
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

	protected void OnDivineWeaponEnhance(int _1, int _1, DivineWeaponEnhanceGroupType _1, int _1)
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
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponEnhanceReq(m_charId, m_groupType, m_index);
	}
}
