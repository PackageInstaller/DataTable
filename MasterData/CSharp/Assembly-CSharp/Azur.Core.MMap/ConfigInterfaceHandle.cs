using System;

namespace Azur.Core.MMap;

public struct ConfigInterfaceHandle : IDisposable
{
	private object _value;

	public bool isValid => _value != null;

	public ConfigInterfaceHandle(object value)
	{
		_value = value;
	}

	public void Dispose()
	{
		ConfigInterfacePool.Instance.Collect(_value);
		_value = null;
	}

	public T As<T>()
	{
		return (T)_value;
	}

	public T TryAs<T>()
	{
		if (_value != null && typeof(T).IsAssignableFrom(_value.GetType()))
		{
			return (T)_value;
		}
		return default;
	}
}
