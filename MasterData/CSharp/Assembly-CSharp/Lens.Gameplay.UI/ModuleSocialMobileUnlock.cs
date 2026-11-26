using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class ModuleSocialMobileUnlock : BaseUIModulesUnlock
{
	private const int SYSTEM_ID = 174;

	public ModuleSocialMobileUnlock()
	{
		m_isCheckOnce = false;
		m_moduleName = "moduleSocialMobile";
	}

	public override bool IsUnlock()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			return AzurWorld.IntegrateMgr.SystemUnlockModule.Check(174);
		}
		return false;
	}

	public override void Register(bool isRegist)
	{
		if (isRegist)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUpdate);
		}
		else
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUpdate);
		}
	}

	private void OnSystemUpdate(ESystemUnlockEvent id, VarList args)
	{
		if (args.GetInt(0) == 174)
		{
			isUnlocked = IsUnlock();
		}
	}
}
