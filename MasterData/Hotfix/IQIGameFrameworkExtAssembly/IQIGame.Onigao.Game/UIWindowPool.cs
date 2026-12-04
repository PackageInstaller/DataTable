using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class UIWindowPool
{
	public class PoolItem : IReusableClass
	{
		public UIBaseWindow window;

		public float expireTime;

		public uint MaxStore => 50u;

		public void OnReset()
		{
			window = null;
			expireTime = 0f;
		}
	}

	private const int CheckDuration = 10;

	private const int MaxDestroyCountEveryTime = 5;

	private const int MaxPoolSize = 50;

	private int _expireTime;

	private List<PoolItem> _pool = new List<PoolItem>(16);

	private float _checkExpireTimer;

	private List<UIBaseWindow> _toDestroyWindows = new List<UIBaseWindow>(5);

	public UIWindowPool(int expireTime)
	{
		_expireTime = expireTime;
	}

	public UIBaseWindow Obtain(Type windowType)
	{
		if (_pool.Count == 0)
		{
			return null;
		}
		foreach (PoolItem item in _pool)
		{
			if (item.window.GetType() == windowType)
			{
				UIBaseWindow window = item.window;
				_pool.Remove(item);
				ClassPool<PoolItem>.Put(item);
				return window;
			}
		}
		return null;
	}

	public void Recycle(UIBaseWindow window)
	{
		if (_pool.Count > 50)
		{
			Destroy(window);
			return;
		}
		PoolItem poolItem = ClassPool<PoolItem>.Get();
		poolItem.window = window;
		poolItem.expireTime = Time.realtimeSinceStartup + (float)_expireTime;
		_pool.Add(poolItem);
	}

	public void Update(float unscaledDeltaTime)
	{
		_checkExpireTimer += unscaledDeltaTime;
		if (!(_checkExpireTimer > 10f))
		{
			return;
		}
		_checkExpireTimer = 0f;
		int num = 0;
		for (int num2 = _pool.Count - 1; num2 >= 0; num2--)
		{
			PoolItem poolItem = _pool.get_Item(num2);
			if (Time.realtimeSinceStartup >= poolItem.expireTime)
			{
				UIBaseWindow window = poolItem.window;
				_pool.RemoveAt(num2);
				ClassPool<PoolItem>.Put(poolItem);
				_toDestroyWindows.Add(window);
				num++;
			}
			if (num >= 5)
			{
				break;
			}
		}
		foreach (UIBaseWindow toDestroyWindow in _toDestroyWindows)
		{
			try
			{
				Destroy(toDestroyWindow);
			}
			catch (Exception message)
			{
				LogGame.LogError(message);
			}
		}
		_toDestroyWindows.Clear();
	}

	private void Destroy(UIBaseWindow window)
	{
		window.Dispose();
	}
}
