using Azur.Gameplay.Units.World;
using Lens.Framework;

namespace Azur.Gameplay.World;

public interface IWorldUnitGroupEventCache : IClass
{
	void AddEvent(string eventData);

	bool ApplyEvent(WorldUnitEventGroupComponent component);

	void Clear();
}
