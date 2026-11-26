using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleMovementBlockNewUnlock : BaseUIModulesUnlock
{
	public ModuleMovementBlockNewUnlock()
	{
		m_moduleName = "moduleMovementBlockNew";
	}

	public override bool IsUnlock()
	{
		return true;
	}
}
