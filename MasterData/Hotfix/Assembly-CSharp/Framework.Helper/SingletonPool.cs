using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Framework.Helper;

public static class SingletonPool
{
	private static Dictionary<Type, object> _singletons = new Dictionary<Type, object>();

	public static void Add<T>(object instance) where T : class, IDisposable
	{
		_singletons.set_Item(typeof(Singleton<T>), instance);
	}

	public static void Remove<T>() where T : class, IDisposable
	{
		_singletons.Remove(typeof(Singleton<T>));
	}

	public static T Get<T>() where T : class, IDisposable
	{
		if (_singletons.TryGetValue(typeof(Singleton<T>), out var value))
		{
			return (T)value;
		}
		return null;
	}

	public static void DestroyAll(params Type[] except)
	{
		Type[] array = _singletons.Keys.ToArray();
		foreach (Type type in array)
		{
			if (!except.ArrayContains(type))
			{
				type.GetMethod("Destroy", BindingFlags.Static | BindingFlags.Public, null, new Type[0], null).Invoke(null, null);
			}
		}
	}
}
