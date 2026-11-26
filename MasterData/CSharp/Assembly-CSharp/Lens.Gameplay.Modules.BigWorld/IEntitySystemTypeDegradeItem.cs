using System;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntitySystemTypeDegradeItem : IWorldDegradeItem
{
	Type systemType { get; }

	void Add(Entity entity);

	void Remove(Entity entity);

	void Clear();
}
