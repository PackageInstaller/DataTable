using CSnap.Gameplay;
using UnityEngine;

namespace CSnap.Client;

public class BaseEffect : ManagedAsset
{
	private Transform _cacheTransform;

	private GameObject _cachedGameObject;

	public Transform CacheTransform
	{
		get
		{
			if (_cacheTransform == null)
			{
				_cacheTransform = gameObject.transform;
			}
			return _cacheTransform;
		}
	}

	public GameObject CachedGameObject
	{
		get
		{
			if (_cachedGameObject == null)
			{
				_cachedGameObject = gameObject;
			}
			return _cachedGameObject;
		}
	}
}
