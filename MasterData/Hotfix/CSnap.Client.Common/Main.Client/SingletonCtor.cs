using System;

namespace Main.Client;

public abstract class SingletonCtor<T> where T : class, new()
{
	protected static T _Instance;

	public static T Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = new T();
			}
			return _Instance;
		}
		set
		{
			_Instance = value;
		}
	}

	protected SingletonCtor()
	{
		if (_Instance != null)
		{
			throw new Exception("This " + typeof(T).ToString() + " Singleton Instance is not null !!!");
		}
		OnCreate();
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnDispose()
	{
	}

	public void Destory()
	{
		OnDispose();
		_Instance = null;
	}
}
