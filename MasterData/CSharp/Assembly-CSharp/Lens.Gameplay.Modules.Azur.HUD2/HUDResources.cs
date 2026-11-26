using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public sealed class HUDResources
{
	private sealed class PoolInstanceState
	{
		public string Path;

		public string OriginalName;

		public InstantiateHandle LoadHandle;

		public bool IsPooled;
	}

	private readonly Dictionary<string, Stack<GameObject>> m_Pool = new Dictionary<string, Stack<GameObject>>();

	private readonly Dictionary<GameObject, PoolInstanceState> m_Instances = new Dictionary<GameObject, PoolInstanceState>();

	private readonly HashSet<HUDResourceHandle> m_Handles = new HashSet<HUDResourceHandle>();

	private readonly List<HUDResourceHandle> m_PendingUpdates = new List<HUDResourceHandle>();

	private readonly List<GameObject> m_DestroyedInstances = new List<GameObject>();

	private Transform m_PoolRoot;

	public HUDResources(Transform _parent)
	{
		GameObject gameObject = new GameObject("ResourcePool");
		gameObject.transform.SetParent(_parent, worldPositionStays: false);
		gameObject.SetActive(value: false);
		m_PoolRoot = gameObject.transform;
	}

	public HUDResourceHandle Instantiate(string _path, Transform _parent)
	{
		if (m_PoolRoot == null)
		{
			return null;
		}
		HUDResourceHandle hUDResourceHandle = new HUDResourceHandle(this, _path, _parent);
		m_Handles.Add(hUDResourceHandle);
		StartLoad(hUDResourceHandle);
		return hUDResourceHandle;
	}

	private void StartLoad(HUDResourceHandle _handle)
	{
		try
		{
			GameObject gameObject = TryGetPooled(_handle);
			if (gameObject != null)
			{
				_handle.m_PendingInstance = gameObject;
			}
			else if (string.IsNullOrEmpty(_handle.Path) || !AzurAssets.CheckLocationValid(_handle.Path))
			{
				CompleteFailure(_handle);
			}
			else
			{
				_handle.m_Actual = AzurAssets.InstantiateAsync(_handle.Path, m_PoolRoot);
			}
		}
		catch (Exception exception)
		{
			Debug.LogError("[HUDResources] Instantiate failed. Path:" + _handle.Path);
			Debug.LogException(exception);
			CompleteFailure(_handle);
		}
	}

	public void Update()
	{
		CleanupDestroyedInstances();
		m_PendingUpdates.Clear();
		foreach (HUDResourceHandle handle in m_Handles)
		{
			if (handle != null && handle.State == EHUDResourceHandleState.Loading && Time.frameCount >= handle.m_ReadyFrame && (handle.m_PendingInstance != null || handle.m_Actual == null || handle.m_Actual.IsDone))
			{
				m_PendingUpdates.Add(handle);
			}
		}
		for (int i = 0; i < m_PendingUpdates.Count; i++)
		{
			HUDResourceHandle hUDResourceHandle = m_PendingUpdates.get_Item(i);
			if (IsPending(hUDResourceHandle))
			{
				if (hUDResourceHandle.m_PendingInstance != null)
				{
					GameObject pendingInstance = hUDResourceHandle.m_PendingInstance;
					hUDResourceHandle.m_PendingInstance = null;
					hUDResourceHandle.Complete(EHUDResourceHandleState.Succeed, pendingInstance);
				}
				else if (hUDResourceHandle.m_Actual == null)
				{
					CompleteFailure(hUDResourceHandle);
				}
				else if (hUDResourceHandle.m_Actual.IsDone)
				{
					CompleteActual(hUDResourceHandle);
				}
			}
		}
		m_PendingUpdates.Clear();
	}

	public void Cancel(HUDResourceHandle _handle)
	{
		Release(_handle, EHUDResourceHandleState.Canceled);
	}

	public void Release(HUDResourceHandle _handle)
	{
		Release(_handle, EHUDResourceHandleState.Released);
	}

	private void Release(HUDResourceHandle _handle, EHUDResourceHandleState _state)
	{
		if (_handle != null && _handle.IsOwnedBy(this) && _handle.State != EHUDResourceHandleState.Released)
		{
			if (_handle.State == EHUDResourceHandleState.Succeed)
			{
				Release(_handle.Instance);
				_state = EHUDResourceHandleState.Released;
			}
			else
			{
				ReleasePendingInstance(_handle);
				ReleaseActual(_handle);
			}
			FinishHandle(_handle, _state);
		}
	}

	private void CompleteActual(HUDResourceHandle _handle)
	{
		if (IsPending(_handle))
		{
			InstantiateHandle actual = _handle.m_Actual;
			if (actual.Status != EOperationStatus.Succeed || !actual.IsValid || !(actual.Result != null) || m_PoolRoot == null)
			{
				CompleteFailure(_handle);
				return;
			}
			GameObject result = actual.Result;
			RegisterInstance(_handle, result, actual);
			_handle.m_Actual = null;
			_handle.Complete(EHUDResourceHandleState.Succeed, result);
		}
	}

	private void CompleteFailure(HUDResourceHandle _handle)
	{
		if (IsPending(_handle))
		{
			ReleasePendingInstance(_handle);
			ReleaseActual(_handle);
			Debug.LogError("[HUDResources] Resource load failed. Path:" + _handle.Path);
			FinishHandle(_handle, EHUDResourceHandleState.Failed);
		}
	}

	private bool IsPending(HUDResourceHandle _handle)
	{
		if (_handle != null && _handle.State == EHUDResourceHandleState.Loading)
		{
			return m_Handles.Contains(_handle);
		}
		return false;
	}

	private HUDResourceHandle FindHandle(GameObject _instance)
	{
		foreach (HUDResourceHandle handle in m_Handles)
		{
			if ((object)handle.Instance == _instance)
			{
				return handle;
			}
		}
		return null;
	}

	private void FinishHandle(HUDResourceHandle _handle, EHUDResourceHandleState _state)
	{
		if (_handle != null && m_Handles.Remove(_handle))
		{
			_handle.Finish(_state);
		}
	}

	private void CleanupDestroyedInstances()
	{
		m_DestroyedInstances.Clear();
		foreach (KeyValuePair<GameObject, PoolInstanceState> instance in m_Instances)
		{
			if (instance.Key == null)
			{
				m_DestroyedInstances.Add(instance.Key);
			}
		}
		for (int i = 0; i < m_DestroyedInstances.Count; i++)
		{
			GameObject gameObject = m_DestroyedInstances.get_Item(i);
			if (m_Instances.TryGetValue(gameObject, out var value))
			{
				if (value.IsPooled)
				{
					RemoveFromPool(value.Path, gameObject);
				}
				RemoveInstance(gameObject, value);
			}
		}
		m_DestroyedInstances.Clear();
	}

	private void ReleaseActual(HUDResourceHandle _handle)
	{
		InstantiateHandle actual = _handle.m_Actual;
		_handle.m_Actual = null;
		ReleaseInstantiateHandle(actual);
	}

	private static void ReleaseInstantiateHandle(InstantiateHandle _handle)
	{
		try
		{
			_handle?.Release();
		}
		catch (Exception exception)
		{
			Debug.LogError("[HUDResources] Instantiate handle release failed.");
			Debug.LogException(exception);
		}
	}

	private void ReleasePendingInstance(HUDResourceHandle _handle)
	{
		GameObject pendingInstance = _handle.m_PendingInstance;
		_handle.m_PendingInstance = null;
		if ((object)pendingInstance != null)
		{
			Release(pendingInstance);
		}
	}

	private GameObject TryGetPooled(HUDResourceHandle _handle)
	{
		string path = _handle.Path;
		if (!m_Pool.TryGetValue(path, out var value))
		{
			return null;
		}
		while (value.Count > 0)
		{
			GameObject gameObject = value.Pop();
			if (!m_Instances.TryGetValue(gameObject, out var value2))
			{
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			else if (gameObject == null)
			{
				RemoveInstance(gameObject, value2);
			}
			else if (value2.IsPooled)
			{
				value2.IsPooled = false;
				RestorePoolName(gameObject, value2);
				return gameObject;
			}
		}
		return null;
	}

	private void RegisterInstance(HUDResourceHandle _handle, GameObject _instance, InstantiateHandle _loadHandle)
	{
		PoolInstanceState poolInstanceState = new PoolInstanceState
		{
			Path = _handle.Path,
			OriginalName = NormalizePoolName(_instance.name),
			LoadHandle = _loadHandle
		};
		m_Instances.set_Item(_instance, poolInstanceState);
		RestorePoolName(_instance, poolInstanceState);
	}

	private static string NormalizePoolName(string _name)
	{
		if (!string.IsNullOrEmpty(_name) && _name.EndsWith("(Clone)", StringComparison.Ordinal))
		{
			return _name.Substring(0, _name.Length - "(Clone)".Length).TrimEnd();
		}
		return _name;
	}

	private static void RestorePoolName(GameObject _instance, PoolInstanceState _state)
	{
		if (_instance != null)
		{
			_instance.name = _state.OriginalName;
		}
	}

	private void Release(GameObject _instance)
	{
		if ((object)_instance == null)
		{
			return;
		}
		if (!m_Instances.TryGetValue(_instance, out var value))
		{
			UnityEngine.Object.Destroy(_instance);
		}
		else if (_instance == null)
		{
			RemoveInstance(_instance, value);
		}
		else
		{
			if (value.IsPooled)
			{
				return;
			}
			if (m_PoolRoot == null)
			{
				RemoveInstance(_instance, value);
				return;
			}
			value.IsPooled = true;
			RestorePoolName(_instance, value);
			if (_instance.activeSelf)
			{
				_instance.SetActive(value: false);
			}
			_instance.transform.SetParent(m_PoolRoot, worldPositionStays: false);
			if (!m_Pool.TryGetValue(value.Path, out var value2))
			{
				m_Pool.set_Item(value.Path, value2 = new Stack<GameObject>());
			}
			value2.Push(_instance);
		}
	}

	private void RemoveInstance(GameObject _instance, PoolInstanceState _state)
	{
		HUDResourceHandle hUDResourceHandle = (_state.IsPooled ? null : FindHandle(_instance));
		m_Instances.Remove(_instance);
		if (hUDResourceHandle != null)
		{
			FinishHandle(hUDResourceHandle, EHUDResourceHandleState.Released);
		}
		if (_state.LoadHandle != null)
		{
			InstantiateHandle loadHandle = _state.LoadHandle;
			_state.LoadHandle = null;
			ReleaseInstantiateHandle(loadHandle);
		}
		else if (_instance != null)
		{
			UnityEngine.Object.Destroy(_instance);
		}
	}

	private void RemoveFromPool(string _path, GameObject _instance)
	{
		if (!m_Pool.TryGetValue(_path, out var value) || value.Count == 0)
		{
			return;
		}
		Stack<GameObject> val = new Stack<GameObject>(value.Count);
		while (value.Count > 0)
		{
			GameObject gameObject = value.Pop();
			if ((object)gameObject != _instance)
			{
				val.Push(gameObject);
			}
		}
		while (val.Count > 0)
		{
			value.Push(val.Pop());
		}
	}

	public void ClearPool()
	{
		CleanupDestroyedInstances();
		foreach (Stack<GameObject> value2 in m_Pool.Values)
		{
			while (value2.Count > 0)
			{
				GameObject gameObject = value2.Pop();
				if (!m_Instances.TryGetValue(gameObject, out var value))
				{
					if (gameObject != null)
					{
						UnityEngine.Object.Destroy(gameObject);
					}
				}
				else
				{
					RemoveInstance(gameObject, value);
				}
			}
		}
		m_Pool.Clear();
	}

	public void Dispose()
	{
		List<HUDResourceHandle> list = new List<HUDResourceHandle>(m_Handles);
		for (int i = 0; i < list.Count; i++)
		{
			Release(list.get_Item(i));
		}
		m_PendingUpdates.Clear();
		m_DestroyedInstances.Clear();
		ClearPool();
		List<GameObject> list2 = new List<GameObject>(m_Instances.Keys);
		for (int j = 0; j < list2.Count; j++)
		{
			GameObject gameObject = list2.get_Item(j);
			if (m_Instances.TryGetValue(gameObject, out var value))
			{
				RemoveInstance(gameObject, value);
			}
		}
		foreach (HUDResourceHandle handle in m_Handles)
		{
			handle.Finish(EHUDResourceHandleState.Released);
		}
		m_Handles.Clear();
		m_Instances.Clear();
		if (m_PoolRoot != null)
		{
			UnityEngine.Object.Destroy(m_PoolRoot.gameObject);
			m_PoolRoot = null;
		}
	}

	public IReadOnlyDictionary<string, (int active, int pooled)> GetPoolStats()
	{
		Dictionary<string, (int, int)> dictionary = new Dictionary<string, (int, int)>();
		foreach (KeyValuePair<string, Stack<GameObject>> item in m_Pool)
		{
			dictionary.set_Item(item.Key, (0, item.Value.Count));
		}
		foreach (PoolInstanceState value2 in m_Instances.Values)
		{
			if (!value2.IsPooled)
			{
				dictionary.TryGetValue(value2.Path, out var value);
				dictionary.set_Item(value2.Path, (value.Item1 + 1, value.Item2));
			}
		}
		return dictionary;
	}
}
