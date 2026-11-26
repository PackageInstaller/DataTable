using System;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntityTypeDegradeItem : IWorldDegradeItem
{
	Type entityType { get; }

	void Add(Entity entity);

	void Remove(Entity entity);

	void Clear();

	void RefreshEntity(Entity entity);
}
