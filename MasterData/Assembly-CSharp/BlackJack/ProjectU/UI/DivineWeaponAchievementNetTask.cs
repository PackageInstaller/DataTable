using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponAchievementNetTask : NetWorkTaskBase
{
	private int m_charId;

	private int m_achievementId;

	public DivineWeaponAchievementNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_achievementId = _1;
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

	protected void OnDivineWeaponEnhance(int _1, int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		m_achievementId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDivineWeaponAchievementStartReq(m_charId, m_achievementId);
	}
}
