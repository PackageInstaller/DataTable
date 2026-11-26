using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class MobileBossBattleUnlock : BaseUIModulesUnlock
{
	public MobileBossBattleUnlock(string moduleName)
	{
		m_isCheckOnce = false;
		m_moduleName = moduleName;
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			if (isRegist)
			{
				EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			}
			else
			{
				EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			}
		}
	}

	public override bool IsUnlock()
	{
		if (VersionCheckHelper.IsInLineReviewState())
		{
			return AppConfigManager.IsMobilePlatformForUI;
		}
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			return !BattleManager.IsInBossBattle();
		}
		return false;
	}

	private void OnBattleStateChanged(EBattleEvents id, VarList args)
	{
		isUnlocked = IsUnlock();
	}
}
