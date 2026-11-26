using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleMainMultiPlayerCityUnlock : BaseUIModulesUnlock
{
	private const int SYSTEM_ID = 1600;

	public ModuleMainMultiPlayerCityUnlock()
	{
		m_isCheckOnce = true;
		m_moduleName = "moduleMainMultiPlayerCity";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		StoreManager.GetStore<SystemUnlockStore>();
		if (isRegist)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemFeatureUnlockedWrapper);
		}
		else
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemFeatureUnlockedWrapper);
		}
	}

	public override bool IsUnlock()
	{
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1600);
	}

	public void SystemFeatureUnlocked(int systemId)
	{
		if (systemId == 1600)
		{
			isUnlocked = true;
		}
	}

	public void SystemFeatureUnlockedWrapper(ESystemUnlockEvent id, VarList args)
	{
		int systemId = args.GetInt(0);
		SystemFeatureUnlocked(systemId);
	}
}
