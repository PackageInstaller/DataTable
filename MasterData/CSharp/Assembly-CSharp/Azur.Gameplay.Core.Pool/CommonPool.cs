using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class CommonPool<T> : IManagedPool where T : class, new()
{
	private int _frequency;

	protected Queue<T> _pool;

	private Type _cacheType;

	private float _lastGetTime;

	private float _lastClearTime;

	private static CommonPool<T> _instance;

	internal PoolSetting setting;

	private string _name;

	public static CommonPool<T> Instance => _instance;

	public int Count => _pool.Count;

	internal bool HighFrequency => _frequency >= 10;

	public static CommonPool<T> CreateInstance(PoolSetting setting = default(PoolSetting))
	{
		if (_instance != null)
		{
			return _instance;
		}
		_instance = new CommonPool<T>(setting);
		PoolManager.Instance?.AddCommonPool(_instance);
		return _instance;
	}

	protected CommonPool(PoolSetting setting)
	{
		UpdateSetting(setting);
		_pool = new Queue<T>();
		_frequency = 0;
		Type typeFromHandle = typeof(T);
		_name = typeFromHandle.ToString();
		_cacheType = typeFromHandle;
	}

	public void UpdateSetting(PoolSetting setting = default(PoolSetting))
	{
		if (setting.Equals(default(PoolSetting)))
		{
			setting.maxCacheCount = 10;
			setting.minKeepCount = 10;
			setting.releaseInternal = 30f;
		}
		this.setting = setting;
	}

	void IManagedPool.Set2MinCount(float time)
	{
		int num = 0;
		if (HighFrequency)
		{
			num = setting.minKeepCount;
		}
		while (_pool.Count > num)
		{
			ReleaseObject(_pool.Dequeue());
		}
		_lastGetTime = time;
		_lastClearTime = time;
	}

	void IManagedPool.AutoCheck(float time)
	{
		if (_pool.Count > 0 && time - _lastClearTime > setting.releaseInternal)
		{
			UpdateFrequency(add: false);
			_lastClearTime = time;
			if (_pool.Count > 0)
			{
				ReleaseObject(_pool.Dequeue());
			}
		}
	}

	protected virtual T CreateTObject()
	{
		return new T();
	}

	protected virtual void ReleaseObject(T obj)
	{
	}

	private void UpdateFrequency(bool add)
	{
		bool highFrequency = HighFrequency;
		if (add)
		{
			_frequency++;
			if (!highFrequency)
			{
				_ = HighFrequency;
			}
			return;
		}
		_frequency--;
		if (highFrequency)
		{
			_ = HighFrequency;
		}
		if (_frequency < 0)
		{
			_frequency = 0;
		}
	}

	public virtual void ReleaseAll()
	{
		_pool.Clear();
		_frequency = 0;
	}

	int IManagedPool.GetCacheTypeHash()
	{
		return _cacheType.GetHashCode();
	}

	public virtual T Get()
	{
		if (Time.time - _lastGetTime < 30f)
		{
			UpdateFrequency(add: true);
		}
		_lastClearTime = (_lastGetTime = Time.time);
		if (_pool.Count <= 0)
		{
			return CreateTObject();
		}
		return _pool.Dequeue();
	}

	public virtual void Recycle(T obj)
	{
		if (obj != null)
		{
			if (obj.GetType() != _cacheType)
			{
				ReleaseObject(obj);
			}
			else if (_pool.Count > setting.maxCacheCount)
			{
				ReleaseObject(obj);
			}
			else
			{
				_pool.Enqueue(obj);
			}
		}
	}
}
