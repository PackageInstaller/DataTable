#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Framework.PrefabPool;

public class PrefabPool : MonoBehaviour, IObjectPool
{
	private Transform _parent;

	private Func<string, Transform, GameObject> _InstantiateFunc;

	private Func<string, string> _PathWrapper;

	public Action<string, Action<GameObject, object>, object, Transform> _AsyncInsantiateFunc;

	private Dictionary<string, Queue<IRecycleObject>> pools = new Dictionary<string, Queue<IRecycleObject>>();

	private Dictionary<GameObject, IRecycleObject> used = new Dictionary<GameObject, IRecycleObject>();

	private HashSet<IRecycleObject> used2 = new HashSet<IRecycleObject>();

	private Dictionary<IRecycleObject, float> delayRelease = new Dictionary<IRecycleObject, float>();

	public List<Action> delayCallbacks = new List<Action>();

	private Dictionary<string, bool> outScreenConfig = new Dictionary<string, bool>();

	public static readonly Vector3 OUT_SCREEN_POSITON = new Vector3(-5000f, -5000f, -5000f);

	public static bool EnableRecord = false;

	private Dictionary<string, int> _recordPoolDic = new Dictionary<string, int>();

	private List<IRecycleObject> list = new List<IRecycleObject>();

	private List<IRecycleObject> toRemove = new List<IRecycleObject>();

	public Transform Parent => _parent;

	public Func<string, Transform, GameObject> InstantiateFunc => _InstantiateFunc;

	public Action<string, Action<GameObject, object>, object, Transform> AsyncInsantiateFunc => _AsyncInsantiateFunc;

	public Func<string, string> m_PathWrapper => _PathWrapper;

	public IRecycleObject GetObject(string category)
	{
		if (m_PathWrapper != null)
		{
			category = m_PathWrapper(category);
		}
		if (!pools.TryGetValue(category, out var value))
		{
			value = new Queue<IRecycleObject>();
			pools.set_Item(category, value);
		}
		if (value.Count > 0)
		{
			IRecycleObject recycleObject = value.Dequeue();
			used2.Add(recycleObject);
			return recycleObject;
		}
		RecycleObject recycleObject2 = new RecycleObject(category, this);
		used2.Add(recycleObject2);
		return recycleObject2;
	}

	public void ReturnObject(string category, IRecycleObject obj, bool keepParent = false)
	{
		if (pools.ContainsKey(category))
		{
			used2.Remove(obj);
			pools.get_Item(category).Enqueue(obj);
			obj.ActionOnRelease(keepParent);
		}
	}

	public IRecycleObject Spawn(string path, Transform parent = null, bool worldPositionStays = false, RecycleType recycleType = RecycleType.SetActive)
	{
		RecycleObject obj = GetObject(path) as RecycleObject;
		obj.RecycleType = recycleType;
		if (parent == null)
		{
			parent = Parent;
		}
		obj.SpawnGameObject(async: false, null, null, parent, worldPositionStays);
		return obj;
	}

	public IRecycleObject SpawnAsync(string path, Action<GameObject, object> callback, object param, Transform parent, bool worldPositionStays = false, RecycleType recycleType = RecycleType.SetActive)
	{
		RecycleObject obj = GetObject(path) as RecycleObject;
		obj.RecycleType = recycleType;
		if (parent == null)
		{
			parent = Parent;
		}
		obj.SpawnGameObject(async: true, callback, param, parent, worldPositionStays);
		return obj;
	}

	public void Preload(string path, int preloadCount, RecycleType recycleType = RecycleType.SetActive)
	{
		for (int i = 0; i < preloadCount; i++)
		{
			RecycleObject obj = GetObject(path) as RecycleObject;
			obj.RecycleType = recycleType;
			obj.SpawnGameObject(async: true, (GameObject a, object b) =>
			{
				ReturnObject(obj.AssetPath, obj);
			}, null, Parent);
		}
	}

	public void PreloadSync(string path, int preloadCount, RecycleType recycleType = RecycleType.SetActive)
	{
		list.Clear();
		for (int i = 0; i < preloadCount; i++)
		{
			IRecycleObject item = Spawn(path, Parent, worldPositionStays: false, recycleType);
			list.Add(item);
		}
		foreach (IRecycleObject item2 in list)
		{
			ReturnObject(item2.AssetPath, item2);
		}
	}

	public void Release(IRecycleObject iro, bool keepParent = false)
	{
		if (iro != null)
		{
			ReturnObject(iro.AssetPath, iro, keepParent);
		}
	}

	public void Release(GameObject gameObject, bool keepParent = false)
	{
		if (!(gameObject == null))
		{
			if (used.ContainsKey(gameObject))
			{
				used.get_Item(gameObject).Release(keepParent);
				used.Remove(gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	public void Release(GameObject gameObject, float delayTime)
	{
		if (used.ContainsKey(gameObject))
		{
			IRecycleObject key = used.get_Item(gameObject);
			delayRelease.TryAdd(key, Time.realtimeSinceStartup + delayTime);
			used.Remove(gameObject);
		}
	}

	public void Init(Func<string, Transform, GameObject> instantiateFunc, Action<string, Action<GameObject, object>, object, Transform> asyncInsantiateFunc, Func<string, string> pathWrapper, Transform parent)
	{
		_InstantiateFunc = instantiateFunc;
		_AsyncInsantiateFunc = asyncInsantiateFunc;
		_PathWrapper = pathWrapper;
		_parent = parent;
	}

	public bool IsOutScreen(string path)
	{
		if (outScreenConfig.ContainsKey(path))
		{
			return outScreenConfig.get_Item(path);
		}
		return false;
	}

	public void Dispose()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (_parent != null)
		{
			foreach (Transform item in _parent)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		used.Clear();
		delayRelease.Clear();
		foreach (IRecycleObject item2 in used2)
		{
			item2.Dispose();
		}
		used2.Clear();
		foreach (KeyValuePair<string, Queue<IRecycleObject>> pool in pools)
		{
			Enumerator<IRecycleObject> enumerator4 = pool.Value.GetEnumerator();
			try
			{
				while (enumerator4.MoveNext())
				{
					enumerator4.Current.Dispose();
				}
			}
			finally
			{
				((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
			}
		}
		_recordPoolDic.Clear();
		pools.Clear();
	}

	public void AddUsed(GameObject obj, IRecycleObject o)
	{
		if (obj != null)
		{
			used.TryAdd(obj, o);
		}
	}

	public void CheckDispose(float time)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (KeyValuePair<string, Queue<IRecycleObject>> pool in pools)
		{
			Queue<IRecycleObject> value = pool.Value;
			_ = value.Count;
			if (value.Count > 0)
			{
				IRecycleObject recycleObject = value.Peek();
				if (realtimeSinceStartup - recycleObject.RecycleTime > time)
				{
					recycleObject.Dispose();
					value.Dequeue();
				}
			}
		}
	}

	public int GetTotalCount()
	{
		int num = 0;
		foreach (KeyValuePair<string, Queue<IRecycleObject>> pool in pools)
		{
			num += pool.Value.Count;
		}
		return num;
	}

	public void ResetAllLoadingStates()
	{
		Log.Publish("[PrefabPool] ResetAllLoadingStates called");
	}

	public void Update()
	{
		if (delayRelease.Count > 0)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			foreach (KeyValuePair<IRecycleObject, float> item in delayRelease)
			{
				if (item.Value < realtimeSinceStartup)
				{
					item.Key.Release();
					toRemove.Add(item.Key);
				}
			}
			if (toRemove.Count > 0)
			{
				foreach (IRecycleObject item2 in toRemove)
				{
					delayRelease.Remove(item2);
				}
				toRemove.Clear();
			}
		}
		if (delayCallbacks.Count <= 0)
		{
			return;
		}
		foreach (Action delayCallback in delayCallbacks)
		{
			delayCallback?.Invoke();
		}
		delayCallbacks.Clear();
	}

	public void SerializeToAsset()
	{
	}

	public void SerializeToJson()
	{
	}

	public Dictionary<string, int> GetAllItemsCountInPool()
	{
		return null;
	}
}
