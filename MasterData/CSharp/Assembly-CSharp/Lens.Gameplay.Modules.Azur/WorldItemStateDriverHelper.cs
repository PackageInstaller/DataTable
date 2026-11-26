using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public static class WorldItemStateDriverHelper
{
	public static WorldItemController TryGetWorldItemController(WorldUnit unit)
	{
		return unit?.GetInstance<WorldItemEntity>()?.m_WorldItemController;
	}
}
