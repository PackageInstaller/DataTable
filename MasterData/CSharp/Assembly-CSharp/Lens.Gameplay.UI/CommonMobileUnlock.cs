using Azur.Gameplay.UI;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI;

public class CommonMobileUnlock : BaseUIModulesUnlock
{
	public override bool IsUnlock()
	{
		return AppConfigManager.IsMobilePlatformForUI;
	}
}
