using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class MobileMountMobileUnlock : BaseUIModulesUnlock
{
	private const int SYSTEM_ID = 101;

	public MobileMountMobileUnlock()
	{
		m_isCheckOnce = false;
		m_moduleName = "moduleMountEditMobile";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemMountUnlockedWrapper);
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			}
		}
		else
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemMountUnlockedWrapper);
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			}
		}
	}

	public override bool IsUnlock()
	{
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		if (AppConfigManager.IsMobilePlatformForUI && store.GetSystemIsOpen(101))
		{
			return !BattleManager.IsInBossBattle();
		}
		return false;
	}

	public void SystemFeatureUnlocked(int systemId)
	{
		if (systemId == 101)
		{
			isUnlocked = IsUnlock();
		}
	}

	public void SystemMountUnlockedWrapper(ESystemUnlockEvent id, VarList args)
	{
		int systemId = args.GetInt(0);
		SystemFeatureUnlocked(systemId);
	}

	private void OnBattleStateChanged(EBattleEvents id, VarList args)
	{
		isUnlocked = IsUnlock();
	}
}
