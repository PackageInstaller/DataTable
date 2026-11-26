using System;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public interface IResStrategyProperty
{
	Type Type { get; }

	string Name { get; }

	Action<string> UISetter { get; }

	Func<string> UIGetter { get; }

	void OnMemoryLevelChange();
}
