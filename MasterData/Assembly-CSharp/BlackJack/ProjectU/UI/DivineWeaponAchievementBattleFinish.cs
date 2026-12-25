using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponAchievementBattleFinish : NetWorkTaskBase
{
	private int m_charId;

	private int m_achievementId;

	private BattleRecord m_battleRecord;

	public DivineWeaponAchievementBattleFinish(int p1, int p2, BattleRecord p3)
	{
		m_charId = p1;
		m_achievementId = p2;
		m_battleRecord = p3;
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

	protected void OnDivineWeaponEnhance(int p1, int p2, int p3, bool p4)
	{
		Result = p1;
		m_charId = p2;
		m_achievementId = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponAchievementBattleFinishReq(m_charId, m_achievementId, m_battleRecord);
	}
}
