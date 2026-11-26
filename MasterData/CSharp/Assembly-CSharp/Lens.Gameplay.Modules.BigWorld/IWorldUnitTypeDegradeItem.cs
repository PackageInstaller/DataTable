using System;
using Azur.Gameplay.Units.World;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IWorldUnitTypeDegradeItem : IWorldDegradeItem
{
	Type worldUnitType { get; }

	void Add(WorldUnit unit);

	void Remove(WorldUnit unit);

	void Clear();
}
