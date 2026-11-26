using System;
using Lens.Framework;

namespace Lens.Gameplay.Managers;

public interface IConflictResolver<T, TLayer> : IClass
{
	Func<SetterData<T, TLayer>, SetterData<T, TLayer>, bool> compareFunc { get; set; }

	int count { get; }

	ConflictEnumerable<T, TLayer> conflicts { get; }

	void Push(SetterData<T, TLayer> data);

	SetterData<T, TLayer> Pop();

	bool TryGet(TLayer layer, out SetterData<T, TLayer> data);

	bool Remove(TLayer layer);

	bool Remove(TLayer layer, out SetterData<T, TLayer> data);
}
