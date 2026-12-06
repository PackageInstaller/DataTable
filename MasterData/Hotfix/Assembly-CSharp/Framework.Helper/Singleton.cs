using System;
using System.Reflection;

namespace Framework.Helper;

public static class Singleton<T> where T : class, IDisposable
{
	private static T _instance;

	private static bool _inCreate;

	public static T Get()
	{
		if (!Valid() && !_inCreate)
		{
			Create();
		}
		return _instance;
	}

	public static void Create()
	{
		if (!Valid())
		{
			_inCreate = true;
			_instance = (T)typeof(T).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], new ParameterModifier[0]).Invoke(new object[0]);
			SingletonPool.Add<T>(_instance);
			_inCreate = false;
		}
	}

	public static void Destroy()
	{
		if (Valid())
		{
			_instance.Dispose();
			SingletonPool.Remove<T>();
			_instance = null;
		}
	}

	public static bool Valid()
	{
		return _instance != null;
	}
}
