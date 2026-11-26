using System;
using System.Collections.Generic;

namespace Azur.Core.MMap;

public class VTypeManager
{
	public static readonly VTypeManager Instance = new VTypeManager();

	private Dictionary<VType, Type> _vmap = new Dictionary<VType, Type>();

	private Dictionary<Type, VType> _map = new Dictionary<Type, VType>();

	private VTypeManager()
	{
	}

	public void Clear()
	{
		_vmap.Clear();
		_map.Clear();
	}

	public Type GetType(VType vtype)
	{
		if (!vtype.typeName.isValid)
		{
			return null;
		}
		if (!_vmap.TryGetValue(vtype, out var value))
		{
			value = Type.GetType(vtype.typeName.value, throwOnError: false);
			if (value != null)
			{
				_vmap.Add(vtype, value);
				_map.Add(value, vtype);
			}
		}
		return value;
	}

	public VType ToVType(Type type)
	{
		if (type == null)
		{
			return default;
		}
		if (!_map.TryGetValue(type, out var value))
		{
			value = new VType(type.AssemblyQualifiedName.ToVString());
			_map.Add(type, value);
			_vmap.Add(value, type);
		}
		return value;
	}
}
