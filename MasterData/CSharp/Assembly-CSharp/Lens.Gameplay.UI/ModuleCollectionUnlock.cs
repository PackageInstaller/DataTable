using Azur.Gameplay.UI;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI;

public class ModuleCollectionUnlock : BaseUIModulesUnlock
{
	public ModuleCollectionUnlock()
	{
		m_moduleName = "moduleCollection";
	}

	public override bool IsUnlock()
	{
		return AppConfigManager.IsMobilePlatformForUI;
	}
}
