using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponAchievementNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_achievementId;

	public DivineWeaponAchievementNetTask(int p1, int p2)
	{
		m_charId = p1;
		m_achievementId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnDivineWeaponAchievementStart += OnDivineWeaponEnhance;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnDivineWeaponAchievementStart -= OnDivineWeaponEnhance;
		}
	}

	protected void OnDivineWeaponEnhance(int p1, int p2, int p3)
	{
		Result = p1;
		m_charId = p2;
		m_achievementId = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponAchievementStartReq(m_charId, m_achievementId);
	}
}
