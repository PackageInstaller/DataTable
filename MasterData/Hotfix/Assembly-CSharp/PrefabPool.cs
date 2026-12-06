using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PrefabPool
{
	public Transform prefab;

	internal GameObject prefabGO;

	public int preloadAmount = 1;

	public bool preloadTime;

	public int preloadFrames = 2;

	public float preloadDelay;

	public bool limitInstances;

	public int limitAmount = 100;

	public bool limitFIFO;

	public bool cullDespawned;

	public int cullAbove = 50;

	public int cullDelay = 60;

	public int cullMaxPerPass = 5;

	public bool _logMessages;

	private bool forceLoggingSilent;

	public bool runDynamicScriptAttach;

	public SpawnPool spawnPool;

	private bool cullingActive;

	internal List<Transform> _spawned = new List<Transform>();

	internal List<Transform> _despawned = new List<Transform>();

	private bool _preloaded;

	public bool logMessages
	{
		get
		{
			if (forceLoggingSilent)
			{
				return false;
			}
			if (spawnPool.logMessages)
			{
				return spawnPool.logMessages;
			}
			return _logMessages;
		}
	}

	public List<Transform> spawned => new List<Transform>(_spawned);

	public List<Transform> despawned => new List<Transform>(_despawned);

	public int totalCount => 0 + _spawned.Count + _despawned.Count;

	internal bool preloaded
	{
		get
		{
			return _preloaded;
		}
		private set
		{
			_preloaded = value;
		}
	}

	public PrefabPool(Transform prefab)
	{
		this.prefab = prefab;
		prefabGO = prefab.gameObject;
	}

	public PrefabPool()
	{
	}

	internal void inspectorInstanceConstructor()
	{
		prefabGO = prefab.gameObject;
		_spawned = new List<Transform>();
		_despawned = new List<Transform>();
	}

	internal void SelfDestruct()
	{
		spawnPool.StopAllCoroutines();
		prefab = null;
		prefabGO = null;
		spawnPool = null;
		foreach (Transform item in _despawned)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		foreach (Transform item2 in _spawned)
		{
			if (item2 != null)
			{
				UnityEngine.Object.Destroy(item2.gameObject);
			}
		}
		_spawned.Clear();
		_despawned.Clear();
	}

	internal bool DespawnInstance(Transform xform)
	{
		return DespawnInstance(xform, sendEventMessage: true);
	}

	internal bool DespawnInstance(Transform xform, bool sendEventMessage)
	{
		_ = logMessages;
		_spawned.Remove(xform);
		_despawned.Add(xform);
		if (sendEventMessage)
		{
			xform.gameObject.BroadcastMessage("OnDespawned", SendMessageOptions.DontRequireReceiver);
		}
		PoolManagerUtils.SetActive(xform.gameObject, state: false);
		if (!cullingActive && cullDespawned && totalCount > cullAbove)
		{
			cullingActive = true;
			spawnPool.StartCoroutine(CullDespawned());
		}
		return true;
	}

	internal IEnumerator CullDespawned()
	{
		_ = logMessages;
		yield return new WaitForSeconds(cullDelay);
		while (totalCount > cullAbove)
		{
			for (int i = 0; i < cullMaxPerPass; i++)
			{
				if (totalCount <= cullAbove)
				{
					break;
				}
				if (_despawned.Count > 0)
				{
					Transform transform = _despawned.get_Item(0);
					_despawned.RemoveAt(0);
					UnityEngine.Object.Destroy(transform.gameObject);
					if (!logMessages)
					{
					}
				}
				else if (logMessages)
				{
					break;
				}
			}
			yield return new WaitForSeconds(cullDelay);
		}
		_ = logMessages;
		cullingActive = false;
		yield return null;
	}

	public bool RemoveObjectImmediate(Transform xform)
	{
		if (xform == null)
		{
			return false;
		}
		if (_spawned.Contains(xform))
		{
			_spawned.Remove(xform);
			return true;
		}
		if (_despawned.Contains(xform))
		{
			_despawned.Remove(xform);
			return true;
		}
		return false;
	}

	public void CullAllDespawned()
	{
		for (int num = _despawned.Count - 1; num >= 0; num--)
		{
			Transform transform = _despawned.get_Item(num);
			if (transform != null)
			{
				if (!transform.name.Contains("特效_UE"))
				{
					_despawned.RemoveAt(num);
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
			else
			{
				_despawned.RemoveAt(num);
			}
		}
	}

	internal Transform SpawnInstance(Vector3 pos, Quaternion rot)
	{
		if (limitInstances && limitFIFO && _spawned.Count >= limitAmount)
		{
			Transform transform = _spawned.get_Item(0);
			_ = logMessages;
			DespawnInstance(transform);
			spawnPool._spawned.Remove(transform);
		}
		Transform transform2;
		if (_despawned.Count == 0)
		{
			transform2 = SpawnNew(pos, rot);
		}
		else
		{
			transform2 = _despawned.get_Item(0);
			if (transform2 == null)
			{
				Debug.LogError("Make sure you didn't delete a despawned instance directly.:" + prefab.name);
				transform2 = SpawnNew(pos, rot);
			}
			_despawned.RemoveAt(0);
			_spawned.Add(transform2);
			_ = logMessages;
			transform2.position = pos;
			transform2.rotation = rot;
			PoolManagerUtils.SetActive(transform2.gameObject, state: true);
		}
		if (transform2 != null)
		{
			transform2.gameObject.BroadcastMessage("OnSpawned", SendMessageOptions.DontRequireReceiver);
		}
		return transform2;
	}

	public Transform SpawnNew()
	{
		return SpawnNew(Vector3.zero, Quaternion.identity);
	}

	public Transform SpawnNew(Vector3 pos, Quaternion rot)
	{
		if (limitInstances && totalCount >= limitAmount)
		{
			_ = logMessages;
			return null;
		}
		if (pos == Vector3.zero)
		{
			pos = spawnPool.group.position;
		}
		if (rot == Quaternion.identity)
		{
			rot = spawnPool.group.rotation;
		}
		Transform transform = null;
		transform = ((!runDynamicScriptAttach) ? UnityEngine.Object.Instantiate(prefab, pos, rot) : UnityEngine.Object.Instantiate(prefab, pos, rot));
		nameInstance(transform);
		Vector3 localScale = transform.transform.localScale;
		Vector3 localPosition = transform.transform.localPosition;
		Quaternion localRotation = transform.transform.localRotation;
		transform.parent = spawnPool.group;
		transform.transform.localScale = localScale;
		transform.transform.localRotation = localRotation;
		transform.transform.localPosition = localPosition;
		if (spawnPool.matchPoolScale)
		{
			transform.localScale = Vector3.one;
		}
		if (spawnPool.matchPoolLayer)
		{
			SetRecursively(transform, spawnPool.gameObject.layer);
		}
		_spawned.Add(transform);
		_ = logMessages;
		return transform;
	}

	private void SetRecursively(Transform xform, int layer)
	{
		xform.gameObject.layer = layer;
		foreach (Transform item in xform)
		{
			SetRecursively(item, layer);
		}
	}

	internal void AddUnpooled(Transform inst, bool despawn)
	{
		nameInstance(inst);
		if (despawn)
		{
			PoolManagerUtils.SetActive(inst.gameObject, state: false);
			_despawned.Add(inst);
		}
		else
		{
			_spawned.Add(inst);
		}
	}

	internal void PreloadInstances()
	{
		if (preloaded)
		{
			return;
		}
		if (prefab == null)
		{
			Debug.LogError($"SpawnPool {spawnPool.poolName} ({prefab.name}): Prefab cannot be null.");
			return;
		}
		if (limitInstances && preloadAmount > limitAmount)
		{
			preloadAmount = limitAmount;
		}
		if (cullDespawned)
		{
			_ = preloadAmount;
			_ = cullAbove;
		}
		if (preloadTime)
		{
			if (preloadFrames > preloadAmount)
			{
				preloadFrames = preloadAmount;
			}
			spawnPool.StartCoroutine(PreloadOverTime());
			return;
		}
		forceLoggingSilent = true;
		while (totalCount < preloadAmount)
		{
			Transform xform = SpawnNew();
			DespawnInstance(xform, sendEventMessage: false);
		}
		forceLoggingSilent = false;
	}

	private IEnumerator PreloadOverTime()
	{
		yield return new WaitForSeconds(preloadDelay);
		int num = preloadAmount - totalCount;
		if (num <= 0)
		{
			yield break;
		}
		int numPerFrame = Math.DivRem(num, preloadFrames, out var remainder);
		forceLoggingSilent = true;
		for (int i = 0; i < preloadFrames; i++)
		{
			int numThisFrame = numPerFrame;
			if (i == preloadFrames - 1)
			{
				numThisFrame += remainder;
			}
			for (int n = 0; n < numThisFrame; n++)
			{
				Transform transform = SpawnNew();
				if (transform != null)
				{
					DespawnInstance(transform);
				}
				yield return null;
			}
			if (totalCount > preloadAmount)
			{
				break;
			}
		}
		forceLoggingSilent = false;
	}

	private void nameInstance(Transform instance)
	{
		instance.name += (totalCount + 1).ToString("#000");
	}
}
