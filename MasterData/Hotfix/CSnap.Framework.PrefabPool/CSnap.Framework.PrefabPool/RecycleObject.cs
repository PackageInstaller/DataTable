#define LOG_PUBLISH
using System;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Framework.PrefabPool;

public class RecycleObject : IRecycleObject
{
	private GameObject _gameObject;

	private Transform _parent;

	private bool _worldPositionStays;

	private Action<GameObject, object> _callback;

	private IPoolable component;

	private float _recycleTime;

	private IRecylceObjectState _State;

	private readonly IObjectPool _pool;

	private IRecycleObjectLoadingState _loadingState;

	private IRecycleObjectError _Error;

	private Vector3 _cachePosition = Vector3.negativeInfinity;

	private Vector3 _cacheScale = Vector3.negativeInfinity;

	private string assetPath { get; set; }

	public float RecycleTime => _recycleTime;

	public IRecylceObjectState State => _State;

	internal RecycleType RecycleType { private get; set; }

	public string AssetPath => assetPath;

	public IRecycleObjectLoadingState LoadingState => _loadingState;

	public IRecycleObjectError Error => _Error;

	public RecycleObject(string path, IObjectPool pool)
	{
		assetPath = path;
		_pool = pool;
	}

	public void SpawnGameObject(bool async, Action<GameObject, object> callback, object param, Transform parent, bool worldPositionStays = false)
	{
		_parent = parent;
		_worldPositionStays = worldPositionStays;
		_callback = callback;
		if (async && _loadingState == IRecycleObjectLoadingState.Loading && _Error == IRecycleObjectError.None)
		{
			return;
		}
		if (async)
		{
			if (_gameObject != null)
			{
				ProcessSpawnWithRecycleType();
				if (_gameObject.TryGetComponent<IPoolable>(out component))
				{
					component.OnSpawn();
				}
				_loadingState = IRecycleObjectLoadingState.Done;
				_SetParent(parent, worldPositionStays);
				_pool.AddUsed(_gameObject, this);
				if (_callback != null)
				{
					_callback(_gameObject, param);
				}
				return;
			}
			_loadingState = IRecycleObjectLoadingState.Loading;
			_pool.AsyncInsantiateFunc(assetPath, (GameObject obj, object p) =>
			{
				if (_loadingState == IRecycleObjectLoadingState.Done)
				{
					UnityEngine.Object.Destroy(obj);
				}
				else
				{
					_loadingState = IRecycleObjectLoadingState.Done;
					if (obj == null)
					{
						Log.Error("load " + assetPath + " faild");
					}
					else
					{
						_gameObject = obj;
						if (_State == IRecylceObjectState.Disposed)
						{
							_callback = null;
							UnityEngine.Object.Destroy(_gameObject);
							_gameObject = null;
							_loadingState = IRecycleObjectLoadingState.None;
						}
						else
						{
							if (_parent != null)
							{
								_SetParent(_parent, _worldPositionStays);
							}
							if (_State == IRecylceObjectState.Released)
							{
								_callback = null;
								if (_gameObject.TryGetComponent<IPoolable>(out component))
								{
									component.OnDespawn();
								}
								ProcessDespawnWithRecycleType();
							}
							else
							{
								ProcessSpawnWithRecycleType();
								if (_gameObject.TryGetComponent<IPoolable>(out component))
								{
									component.OnSpawn();
								}
								if (_gameObject != null)
								{
									_Error = IRecycleObjectError.None;
								}
								else
								{
									_Error = IRecycleObjectError.Failed;
								}
								_pool.AddUsed(_gameObject, this);
								if (_callback != null)
								{
									_callback(obj, p);
								}
							}
						}
					}
				}
			}, param, parent);
			return;
		}
		if (_gameObject != null)
		{
			_loadingState = IRecycleObjectLoadingState.Done;
			ProcessSpawnWithRecycleType();
			if (_gameObject.TryGetComponent<IPoolable>(out component))
			{
				component.OnSpawn();
			}
			_pool.AddUsed(_gameObject, this);
			_SetParent(parent, worldPositionStays);
			return;
		}
		_loadingState = IRecycleObjectLoadingState.Done;
		_gameObject = _pool.InstantiateFunc(assetPath, parent);
		if (_gameObject == null)
		{
			Log.Error("load " + assetPath + " faild");
			return;
		}
		if (_parent != null)
		{
			_SetParent(_parent, _worldPositionStays);
		}
		ProcessSpawnWithRecycleType();
		if (_gameObject.TryGetComponent<IPoolable>(out component))
		{
			component.OnSpawn();
		}
		if (_gameObject != null)
		{
			_Error = IRecycleObjectError.None;
		}
		else
		{
			_Error = IRecycleObjectError.Failed;
		}
		_pool.AddUsed(_gameObject, this);
	}

	public void ActionOnGet()
	{
	}

	public void ActionOnDestroy()
	{
		_State = IRecylceObjectState.Disposed;
		if (_gameObject != null)
		{
			UnityEngine.Object.Destroy(_gameObject);
			_gameObject = null;
		}
	}

	private void _SetParent(Transform parent, bool worldPositionStays = false)
	{
		if (parent != null)
		{
			_gameObject.transform.SetParent(parent, worldPositionStays);
		}
	}

	public void ActionOnRelease(bool keepParent = false)
	{
		_State = IRecylceObjectState.Released;
		_recycleTime = Time.realtimeSinceStartup;
		try
		{
			if (_gameObject != null)
			{
				ProcessDespawnWithRecycleType();
				if (_gameObject.TryGetComponent<IPoolable>(out component))
				{
					component.OnDespawn();
				}
				if (!keepParent)
				{
					_SetParent(_pool.Parent);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error(ex.ToString());
		}
	}

	public void Release(bool keepParent = false)
	{
		_pool.Release(this, keepParent);
	}

	public void Dispose()
	{
		_State = IRecylceObjectState.Disposed;
		if (_gameObject != null)
		{
			UnityEngine.Object.Destroy(_gameObject);
		}
	}

	public GameObject GetGameObject()
	{
		return _gameObject;
	}

	private void ProcessSpawnWithRecycleType()
	{
		if (RecycleType != RecycleType.SetActive && !_gameObject.activeSelf)
		{
			_gameObject.SetActive(value: true);
		}
		if (RecycleType == RecycleType.OutScreen)
		{
			if (float.IsNegativeInfinity(_cachePosition.x) || float.IsNegativeInfinity(_cachePosition.y) || float.IsNegativeInfinity(_cachePosition.z))
			{
				_cachePosition = Vector3.zero;
			}
			_gameObject.transform.localPosition = _cachePosition;
			_cachePosition = Vector3.negativeInfinity;
		}
		else if (RecycleType == RecycleType.SetScale)
		{
			if (float.IsNegativeInfinity(_cacheScale.x) || float.IsNegativeInfinity(_cacheScale.y) || float.IsNegativeInfinity(_cacheScale.z))
			{
				_cacheScale = Vector3.one;
			}
			_gameObject.transform.localScale = _cacheScale;
			_cacheScale = Vector3.negativeInfinity;
		}
		else
		{
			_gameObject.SetActive(value: true);
		}
	}

	private void ProcessDespawnWithRecycleType()
	{
		if (RecycleType == RecycleType.OutScreen)
		{
			_cachePosition = _gameObject.transform.localPosition;
			_gameObject.transform.localPosition = PrefabPool.OUT_SCREEN_POSITON;
		}
		else if (RecycleType == RecycleType.SetScale)
		{
			_cacheScale = _gameObject.transform.localScale;
			_gameObject.transform.localScale = Vector3.zero;
		}
		else
		{
			_gameObject.SetActive(value: false);
		}
	}
}
