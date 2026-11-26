using System;
using System.Collections.Generic;
using Azur.Core.Collection;

namespace Azur.Core.MMap;

public class ConfigInterfacePool
{
	public static readonly ConfigInterfacePool Instance = new ConfigInterfacePool();

	private SharedListPool<object> _listPool = new SharedListPool<object>(100);

	private Dictionary<Type, SharedList<object>> _typePool = new Dictionary<Type, SharedList<object>>();

	public void Clear()
	{
		foreach (System.Collections.Generic.KeyValuePair<Type, SharedList<object>> item in _typePool)
		{
			item.Value.Clear();
		}
		_typePool.Clear();
	}

	public object Get(Type realType)
	{
		CheckType(realType);
		if (!_typePool.TryGetValue(realType, out var value))
		{
			value = _listPool.GetList();
			_typePool.Add(realType, value);
		}
		if (value.Count > 0)
		{
			return value.Pop();
		}
		return Activator.CreateInstance(realType);
	}

	public void Collect(object obj)
	{
		if (obj is IAzurConfig azurConfig)
		{
			azurConfig.pointerOffset = 0;
			Type type = obj.GetType();
			CheckType(type);
			if (!_typePool.TryGetValue(type, out var value))
			{
				value = _listPool.GetList();
				_typePool.Add(type, value);
			}
			value.Push(obj);
		}
	}

	private void CheckType(Type realType)
	{
		if (realType == null || realType.IsAbstract || !realType.IsValueType || !typeof(IAzurConfig).IsAssignableFrom(realType))
		{
			throw new Exception($"Invalid realType: {realType}");
		}
	}
}
