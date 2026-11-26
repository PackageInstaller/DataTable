using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleMainCityChatUnlock : BaseUIModulesUnlock
{
	private const int CHAT_SYSTEM_ID = 18;

	public ModuleMainCityChatUnlock()
	{
		m_isCheckOnce = true;
		m_moduleName = "moduleMainCityChat";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemChatUnlockedWrapper);
		}
		else
		{
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemChatUnlockedWrapper);
		}
	}

	public override bool IsUnlock()
	{
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(18);
	}

	public void SystemFeatureUnlocked(int systemId)
	{
		if (systemId == 18)
		{
			isUnlocked = true;
		}
	}

	public void SystemChatUnlockedWrapper(ESystemUnlockEvent id, VarList args)
	{
		int systemId = args.GetInt(0);
		SystemFeatureUnlocked(systemId);
	}
}
