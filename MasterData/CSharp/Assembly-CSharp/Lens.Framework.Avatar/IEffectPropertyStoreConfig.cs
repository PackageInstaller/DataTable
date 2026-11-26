using System;

namespace Lens.Framework.Avatar;

public interface IEffectPropertyStoreConfig<TKey>
{
	int count { get; }

	int ToIndex(TKey key);

	bool TryGetPropertyType(TKey key, out Type propertyType);

	T GetDefaultValue<T>(TKey key);

	bool IsDefaultValue<T>(TKey key, T value);
}
