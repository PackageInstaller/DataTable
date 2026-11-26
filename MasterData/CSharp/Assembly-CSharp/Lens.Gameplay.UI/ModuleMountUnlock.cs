using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleMountUnlock : BaseUIModulesUnlock
{
	private const int MOUNT_SYSTEM_ID = 10;

	public ModuleMountUnlock()
	{
		m_isCheckOnce = false;
		m_moduleName = "moduleMount";
		isUnlocked = IsUnlock();
		if (!isUnlocked)
		{
			StoreManager.GetStore<SystemUnlockStore>();
		}
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemMountUnlockedWrapper);
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.OnBanChange, SystemMountBanChange);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		}
		else
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemMountUnlockedWrapper);
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.OnBanChange, SystemMountBanChange);
			EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
		}
	}

	public override bool IsUnlock()
	{
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		if (VersionCheckHelper.IsInLineReviewState())
		{
			return store.GetSystemIsOpen(10);
		}
		if (store.GetSystemIsOpen(10))
		{
			return !BattleManager.IsInBossBattle();
		}
		return false;
	}

	public void SystemFeatureUnlocked(int systemId)
	{
		if (systemId == 10)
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

	public void SystemMountBanChange(ESystemUnlockEvent id, VarList args)
	{
		isUnlocked = IsUnlock();
	}
}
