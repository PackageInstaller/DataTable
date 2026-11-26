using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleProductQuickUnlock : BaseUIModulesUnlock
{
	private const int PRODUCT_QUICK_SYSTEM_ID = 164;

	public ModuleProductQuickUnlock()
	{
		m_isCheckOnce = true;
		m_moduleName = "moduleProductQuick";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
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
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(164);
	}

	public void SystemFeatureUnlocked(int systemId)
	{
		if (systemId == 164)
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
