using System.Collections.Generic;
using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public class ConfigConvertPool
{
	private ArcSingleCache<int, object> _commonCache;

	private object _newObject;

	public static ConfigConvertPool Instance => AzurConfigManager.Instance.configConvertPool;

	public ConfigConvertPool(int capacity)
	{
		_commonCache = new ArcSingleCache<int, object>(CreateObject, FreeObject, capacity);
	}

	private object CreateObject(int pointerOffset)
	{
		object newObject = _newObject;
		_newObject = null;
		return newObject;
	}

	private void FreeObject(int pointerOffset, object obj)
	{
	}

	public AnimationCurve ToAnimationCurve(ConfigAnimationCurve configCurve)
	{
		_newObject = null;
		int pointerOffset = configCurve.pointerOffset;
		if (_commonCache.TryGet(pointerOffset, out var value))
		{
			return value as AnimationCurve;
		}
		AnimationCurve result = (AnimationCurve)(_newObject = configCurve.ConvertToAnimationCurve());
		_commonCache.Get(pointerOffset);
		return result;
	}

	public AnimationCurve ToAnimationCurve(ConfigMyCurve configCurve)
	{
		_newObject = null;
		int pointerOffset = configCurve.pointerOffset;
		if (_commonCache.TryGet(pointerOffset, out var value))
		{
			return value as AnimationCurve;
		}
		AnimationCurve result = (AnimationCurve)(_newObject = configCurve.ConvertToAnimationCurve());
		_commonCache.Get(pointerOffset);
		return result;
	}

	public MyCurve ToMyCurve(ConfigMyCurve configCurve)
	{
		_newObject = null;
		int pointerOffset = configCurve.pointerOffset;
		if (_commonCache.TryGet(pointerOffset, out var value))
		{
			return value as MyCurve;
		}
		MyCurve result = (MyCurve)(_newObject = configCurve.ConvertToMyCurve());
		_commonCache.Get(pointerOffset);
		return result;
	}

	public T[] ToArray<T>(ConfigArray<T> configArray) where T : unmanaged
	{
		_newObject = null;
		int pointerOffset = configArray.pointerOffset;
		if (_commonCache.TryGet(pointerOffset, out var value))
		{
			return value as T[];
		}
		T[] result = (T[])(_newObject = configArray.ConvertToArray());
		_commonCache.Get(pointerOffset);
		return result;
	}

	public List<T> ToList<T>(ConfigArray<T> configArray) where T : unmanaged
	{
		_newObject = null;
		int pointerOffset = configArray.pointerOffset;
		if (_commonCache.TryGet(pointerOffset, out var value))
		{
			return value as List<T>;
		}
		List<T> result = (List<T>)(_newObject = configArray.ConvertToList());
		_commonCache.Get(pointerOffset);
		return result;
	}

	public void Clear()
	{
		_commonCache.Clear();
	}
}
