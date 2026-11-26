using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderLoader2
{
	private Transform m_root;

	private Dictionary<VString, InstantiateHandle> m_instantiateHandles = new Dictionary<VString, InstantiateHandle>();

	private Dictionary<VString, int> m_prefabLoadRefCountDic = new Dictionary<VString, int>();

	private Dictionary<Collider, CollisionSoundTag> m_streamSoundTags = new Dictionary<Collider, CollisionSoundTag>();

	private Dictionary<VString, Collider[]> m_prefabColliders = new Dictionary<VString, Collider[]>();

	private WorldSceneColliderRuntimeData m_info;

	private Action<InstantiateHandle> m_registerPrefabSoundTags;

	private Queue<Collider> m_obstacleColliderQueue = new Queue<Collider>(9);

	public Dictionary<Collider, CollisionSoundTag> StreamSoundTags => m_streamSoundTags;

	public void Init(WorldSceneColliderRuntimeData info, Transform root)
	{
		m_info = info;
		m_root = root;
		m_registerPrefabSoundTags = RegisterPrefabSoundTags;
		InitGameObjectPool();
	}

	public void Release()
	{
		foreach (KeyValuePair<VString, InstantiateHandle> instantiateHandle in m_instantiateHandles)
		{
			instantiateHandle.Value.Release(15);
		}
		m_instantiateHandles.Clear();
		m_streamSoundTags.Clear();
		m_prefabColliders.Clear();
		while (m_obstacleColliderQueue.Count > 0)
		{
			Collider collider = m_obstacleColliderQueue.Dequeue();
			if (collider != null)
			{
				CoreUtils.Destroy(collider.gameObject);
			}
		}
		m_obstacleColliderQueue.Clear();
	}

	public void LoadColliderPrefab(VString prefabPath, Action<InstantiateHandle> oneColliderLoadFinishCallBack)
	{
		if (!m_prefabLoadRefCountDic.TryGetValue(prefabPath, out var value))
		{
			value++;
			m_prefabLoadRefCountDic.Add(prefabPath, value);
			InstantiateHandle instantiateHandle = AzurAssets.InstantiateAsyncVString(prefabPath, m_root, LoadPriority.Critical, isRealInstantiateAsync: true);
			instantiateHandle.Completed += m_registerPrefabSoundTags;
			instantiateHandle.Completed += oneColliderLoadFinishCallBack;
			m_instantiateHandles.Add(prefabPath, instantiateHandle);
		}
		else
		{
			value++;
			m_prefabLoadRefCountDic.set_Item(prefabPath, value);
			InstantiateHandle instantiateHandle2 = m_instantiateHandles.get_Item(prefabPath);
			if (instantiateHandle2.IsDone)
			{
				oneColliderLoadFinishCallBack?.Invoke(instantiateHandle2);
			}
			else
			{
				instantiateHandle2.Completed += oneColliderLoadFinishCallBack;
			}
		}
	}

	public void ReleaseColliderPrefab(VString prefabPath, Action<InstantiateHandle> callback)
	{
		if (!m_prefabLoadRefCountDic.TryGetValue(prefabPath, out var value))
		{
			return;
		}
		value--;
		if (!m_instantiateHandles.TryGetValue(prefabPath, out var value2))
		{
			return;
		}
		value2.Completed -= callback;
		if (value <= 0)
		{
			value2.Completed -= m_registerPrefabSoundTags;
			if (m_prefabColliders.TryGetValue(prefabPath, out var value3))
			{
				Collider[] array = value3;
				foreach (Collider collider in array)
				{
					if (!(collider == null))
					{
						m_streamSoundTags.Remove(collider);
						UpdateColliderIndex(collider, isAdd: false);
					}
				}
				m_prefabColliders.Remove(prefabPath);
			}
			m_prefabLoadRefCountDic.Remove(prefabPath);
			value2.Release(15);
			m_instantiateHandles.Remove(prefabPath);
		}
		else
		{
			m_prefabLoadRefCountDic.set_Item(prefabPath, value);
		}
	}

	private void InitGameObjectPool()
	{
		for (int i = 0; i < 9; i++)
		{
			m_obstacleColliderQueue.Enqueue(NewColliderObject(EColliderType.Box));
		}
	}

	public Collider GetObstacleColliderObject()
	{
		if (m_obstacleColliderQueue.Count > 0)
		{
			return m_obstacleColliderQueue.Dequeue();
		}
		return NewColliderObject(EColliderType.Box);
	}

	public void ReturnObstacleColliderObject(Collider collider)
	{
		collider.enabled = false;
		m_obstacleColliderQueue.Enqueue(collider);
	}

	public Collider NewColliderObject(EColliderType type)
	{
		Collider collider = null;
		GameObject gameObject = new GameObject($"[collider-{type}]");
		gameObject.transform.SetParent(m_root);
		collider = type switch
		{
			EColliderType.Box => (Collider)gameObject.AddComponent<BoxCollider>(), 
			EColliderType.Sphere => gameObject.AddComponent<SphereCollider>(), 
			EColliderType.Capsule => gameObject.AddComponent<CapsuleCollider>(), 
			_ => gameObject.AddComponent<MeshCollider>(), 
		};
		collider.enabled = false;
		return collider;
	}

	private void RegisterPrefabSoundTags(InstantiateHandle handle)
	{
		if (handle.Status != EOperationStatus.Succeed)
		{
			return;
		}
		VString vString = handle.assetHandle.GetAssetInfo().VString;
		PrefabColliderInfo component = handle.Result.GetComponent<PrefabColliderInfo>();
		if (component == null || m_prefabColliders.TryGetValue(vString, out var value))
		{
			return;
		}
		value = new Collider[component.colliderDataList.Count];
		for (int i = 0; i < component.colliderDataList.Count; i++)
		{
			PrefabColliderData prefabColliderData = component.colliderDataList.get_Item(i);
			if (prefabColliderData.collider != null && prefabColliderData.collisionSoundTag != null)
			{
				CollisionSoundTag collisionSoundTag = prefabColliderData.collisionSoundTag;
				collisionSoundTag.SetColliderType(collisionSoundTag.colliderType);
				m_streamSoundTags.set_Item(prefabColliderData.collider, prefabColliderData.collisionSoundTag);
				value[i] = prefabColliderData.collider;
				UpdateColliderIndex(prefabColliderData.collider, isAdd: true);
			}
		}
		m_prefabColliders.set_Item(vString, value);
	}

	public CollisionSoundTag GetSoundTagComponent(Collider collider)
	{
		if (m_streamSoundTags.TryGetValue(collider, out var value))
		{
			return value;
		}
		return null;
	}

	private void UpdateColliderIndex(Collider collider, bool isAdd)
	{
		if (collider is BoxCollider)
		{
			ColliderStreaming.BoxColliderCount += (isAdd ? 1 : (-1));
		}
		else if (collider is SphereCollider)
		{
			ColliderStreaming.SphereColliderCount += (isAdd ? 1 : (-1));
		}
		else if (collider is CapsuleCollider)
		{
			ColliderStreaming.CapsuleColliderCount += (isAdd ? 1 : (-1));
		}
		else if (collider is MeshCollider)
		{
			ColliderStreaming.MeshColliderCount += (isAdd ? 1 : (-1));
		}
		ColliderStreaming.ColliderCount += (isAdd ? 1 : (-1));
	}
}
