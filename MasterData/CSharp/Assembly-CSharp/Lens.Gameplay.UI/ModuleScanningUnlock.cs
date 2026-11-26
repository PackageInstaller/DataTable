using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI;

public class ModuleScanningUnlock : BaseUIModulesUnlock
{
	private const int SCANNING_SYSTEM_ID = 43;

	public ModuleScanningUnlock()
	{
		m_isCheckOnce = false;
		m_moduleName = "moduleScanning";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemScanningUnlockedWrapper);
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				EventAdapter<EBattleEvents>.instance?.Listen(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			}
		}
		else
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemScanningUnlockedWrapper);
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				EventAdapter<EBattleEvents>.instance?.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChanged);
			}
		}
	}

	public override bool IsUnlock()
	{
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(43);
	}

	public void SystemFeatureUnlocked(int systemId)
	{
		if (systemId == 43)
		{
			isUnlocked = IsUnlock();
		}
	}

	public void SystemScanningUnlockedWrapper(ESystemUnlockEvent id, VarList args)
	{
		int systemId = args.GetInt(0);
		SystemFeatureUnlocked(systemId);
	}

	private void OnBattleStateChanged(EBattleEvents id, VarList args)
	{
		isUnlocked = IsUnlock();
	}
}
