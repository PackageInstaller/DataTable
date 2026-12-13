using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponAchievementBattleFinish : NetWorkTaskBase
{
	private int m_charId;

	private int m_achievementId;

	private BattleRecord m_battleRecord;

	public DivineWeaponAchievementBattleFinish(int _1, int _1, BattleRecord _1)
	{
		m_charId = _1;
		m_achievementId = _1;
		m_battleRecord = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnDivineWeaponAchievementBattleFinish += OnDivineWeaponEnhance;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnDivineWeaponAchievementBattleFinish -= OnDivineWeaponEnhance;
		}
	}

	protected void OnDivineWeaponEnhance(int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		m_charId = _1;
		m_achievementId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponAchievementBattleFinishReq(m_charId, m_achievementId, m_battleRecord);
	}
}
