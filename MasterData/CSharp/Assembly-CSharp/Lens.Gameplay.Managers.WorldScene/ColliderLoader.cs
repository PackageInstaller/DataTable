using System;
using System.Collections.Generic;
using System.Diagnostics;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderLoader
{
	private ColliderStreaming m_colliderStreaming;

	private Dictionary<int, MeshData> m_totalMeshDataDic = new Dictionary<int, MeshData>();

	private Queue<(MeshData, int)> m_packageColliderObjectQueue = new Queue<(MeshData, int)>(2000);

	private Queue<(MeshData, int)> m_releaseColliderObjectQueue = new Queue<(MeshData, int)>(2000);

	private Queue<Collider> m_obstacleColliderQueue = new Queue<Collider>(9);

	private Stopwatch m_watch;

	private Transform m_root;

	private Stack<Collider>[] m_colliderPool = new Stack<Collider>[4]
	{
		new Stack<Collider>(),
		new Stack<Collider>(),
		new Stack<Collider>(),
		new Stack<Collider>()
	};

	private Dictionary<Collider, CollisionSoundTag> m_streamSoundTags = new Dictionary<Collider, CollisionSoundTag>();

	private ColliderConfigData2SOData m_configData2;

	public int PackageColliderNum => m_packageColliderObjectQueue.Count;

	public int ReleaseColliderNum => m_releaseColliderObjectQueue.Count;

	public MeshData GetMeshData(int colliderID)
	{
		return m_totalMeshDataDic.GetValueOrDefault(colliderID);
	}

	public void Init(ColliderStreaming streaming, ColliderConfigData2SOData configData2, Transform root)
	{
		m_colliderStreaming = streaming;
		m_configData2 = configData2;
		m_root = root;
		m_watch = Stopwatch.StartNew();
		InitGameObjectPool();
	}

	public void Update()
	{
		UpdateUnloadingColliderObject();
		UpdateLoadingColliderObject();
	}

	private void UpdateUnloadingColliderObject(bool ignoreLimit = false)
	{
		if (m_releaseColliderObjectQueue.Count == 0)
		{
			return;
		}
		long elapsedMilliseconds = m_watch.ElapsedMilliseconds;
		while (m_releaseColliderObjectQueue.Count > 0)
		{
			var (meshData, num) = m_releaseColliderObjectQueue.Dequeue();
			if (meshData.loadRequestId == num)
			{
				ReleaseMeshData(meshData);
				if (!ignoreLimit && !Macro.isForceSyncLoadAsset && m_watch.ElapsedMilliseconds - elapsedMilliseconds >= ColliderStreaming.ReleaseColliderObjectMaxTime)
				{
					break;
				}
			}
		}
	}

	public void AddReleaseMeshDataByLimit(MeshData data)
	{
		m_releaseColliderObjectQueue.Enqueue((data, data.loadRequestId));
	}

	public void ReleaseMeshData(MeshData data)
	{
		EColliderType colliderType = data.colliderInfo2.colliderType;
		data.colliderMesh = null;
		ReleaseColliderObject(data.collider, colliderType);
		data.meshHandle?.Release(15);
		PoolClass<MeshData>.Release(data);
	}

	public void RemoveColliderCallBack(int colliderID, Action oneColliderLoadFinishCallBack, bool immediateRelease = false)
	{
		if (!m_totalMeshDataDic.TryGetValue(colliderID, out var value))
		{
			return;
		}
		MeshData meshData = value;
		meshData.callback = (Action)Delegate.Remove(meshData.callback, oneColliderLoadFinishCallBack);
		value.refCount--;
		if (value.refCount == 0)
		{
			m_totalMeshDataDic.Remove(colliderID);
			if (immediateRelease)
			{
				ReleaseMeshData(value);
			}
			else
			{
				AddReleaseMeshDataByLimit(value);
			}
		}
		else if (value.refCount < 0)
		{
			MJLog.LogError("meshData.refCount < 0 colliderIndex:{0}", value.colliderID);
		}
	}

	public void LoadCollider(int colliderID, ColliderConfigData2SOData colliderConfigData, Action oneColliderLoadFinishCallBack)
	{
		if (!m_totalMeshDataDic.TryGetValue(colliderID, out var value))
		{
			value = PoolClass<MeshData>.Get();
			value.refCount++;
			m_totalMeshDataDic.Add(colliderID, value);
			value.colliderID = colliderID;
			value.colliderSOData = colliderConfigData;
			EColliderType colliderType = value.colliderInfo2.colliderType;
			MeshData meshData = value;
			meshData.callback = (Action)Delegate.Combine(meshData.callback, oneColliderLoadFinishCallBack);
			if (colliderType == EColliderType.Mesh)
			{
				if (value.colliderSOData.GetColliderLodMeshCount(value.colliderID) > 0)
				{
					int lodIndex = 0;
					int colliderLodMesh = value.colliderSOData.GetColliderLodMesh(value.colliderID, lodIndex);
					LoadLodMesh(value, colliderConfigData, colliderType, colliderLodMesh);
				}
			}
			else
			{
				AddPackageColliderObject(value);
			}
		}
		else
		{
			value.refCount++;
			if (value.meshDataLoadType == MeshDataLoadType.Instanced)
			{
				oneColliderLoadFinishCallBack?.Invoke();
				return;
			}
			MeshData meshData2 = value;
			meshData2.callback = (Action)Delegate.Combine(meshData2.callback, oneColliderLoadFinishCallBack);
		}
	}

	public void LoadLodMesh(int colliderID, ColliderConfigData2SOData colliderConfigData, EColliderType type, int lodMeshId)
	{
		if (m_totalMeshDataDic.TryGetValue(colliderID, out var value))
		{
			LoadLodMesh(value, colliderConfigData, type, lodMeshId);
		}
	}

	private void LoadLodMesh(MeshData meshData, ColliderConfigData2SOData colliderConfigData, EColliderType type, int lodMeshId)
	{
		if (type == EColliderType.Mesh && (meshData.currentLodMeshId != lodMeshId || !(meshData.colliderMesh != null)))
		{
			RequestLoad(meshData, colliderConfigData, lodMeshId);
		}
	}

	private void RequestLoad(MeshData meshData, ColliderConfigData2SOData colliderConfigData, int lodMeshId)
	{
		meshData.meshDataLoadType = MeshDataLoadType.StartLoadMesh;
		VString meshName = colliderConfigData.GetMeshName(lodMeshId);
		int currentRequestId = meshData.loadRequestId;
		AzurAssets.LoadAssetVString<Mesh>(meshName, !Macro.isForceSyncLoadAsset, LoadPriority.Extra).Completed += (AssetHandle h) =>
		{
			if (currentRequestId != meshData.loadRequestId)
			{
				h.Release();
			}
			else if (h.Status == EOperationStatus.Succeed)
			{
				meshData.meshDataLoadType = MeshDataLoadType.LoadedMesh;
				UnloadMesh(meshData);
				meshData.meshHandle = h;
				meshData.colliderMesh = h.GetAssetObject<Mesh>();
				meshData.currentLodMeshId = lodMeshId;
				if (meshData.collider != null)
				{
					if (meshData.collider is MeshCollider meshCollider)
					{
						meshCollider.sharedMesh = meshData.colliderMesh;
					}
				}
				else if (meshData.colliderMesh != null)
				{
					AddPackageColliderObject(meshData);
				}
			}
			else
			{
				meshData.meshDataLoadType = MeshDataLoadType.LoadMeshFailed;
				meshData.callback?.Invoke();
				h.Release();
			}
		};
	}

	private void UnloadMesh(MeshData meshData)
	{
		meshData.meshHandle?.Release();
		meshData.colliderMesh = null;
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
		gameObject.AddComponent<CollisionSoundTag>();
		gameObject.isStatic = true;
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

	public void AddPackageColliderObject(MeshData data)
	{
		data.meshDataLoadType = MeshDataLoadType.StartInstance;
		m_packageColliderObjectQueue.Enqueue((data, data.loadRequestId));
	}

	private void UpdateLoadingColliderObject()
	{
		if (m_packageColliderObjectQueue.Count == 0)
		{
			return;
		}
		long elapsedMilliseconds = m_watch.ElapsedMilliseconds;
		while (m_packageColliderObjectQueue.Count > 0)
		{
			var (meshData, num) = m_packageColliderObjectQueue.Dequeue();
			if (meshData.loadRequestId == num)
			{
				GetColliderObject(meshData);
				if (!Macro.isForceSyncLoadAsset && m_watch.ElapsedMilliseconds - elapsedMilliseconds >= ColliderStreaming.PackageColliderObjectMaxTime)
				{
					break;
				}
			}
		}
	}

	public void GetColliderObject(MeshData data)
	{
		data.meshDataLoadType = MeshDataLoadType.Instanced;
		EColliderType colliderType = data.colliderInfo2.colliderType;
		Stack<Collider> val = m_colliderPool[(uint)colliderType];
		if (val.Count == 0)
		{
			Collider collider = NewColliderObject(colliderType);
			data.collider = collider;
			SetColliderObjectInfo(data);
		}
		else
		{
			Collider collider2 = val.Pop();
			data.collider = collider2;
			SetColliderObjectInfo(data);
		}
	}

	private void SetColliderObjectInfo(MeshData data)
	{
		EColliderType colliderType = data.colliderInfo2.colliderType;
		Collider collider = data.collider;
		CollisionSoundTag component = collider.GetComponent<CollisionSoundTag>();
		m_streamSoundTags.Add(collider, component);
		ColliderStreaming.ColliderCount++;
		switch (colliderType)
		{
		case EColliderType.Box:
		{
			ColliderStreaming.BoxColliderCount++;
			BoxCollider obj3 = collider as BoxCollider;
			obj3.center = data.colliderInfo2.center;
			obj3.size = data.colliderInfo2.size;
			break;
		}
		case EColliderType.Sphere:
		{
			ColliderStreaming.SphereColliderCount++;
			SphereCollider obj2 = collider as SphereCollider;
			obj2.center = data.colliderInfo2.center;
			obj2.radius = data.colliderInfo2.radius;
			break;
		}
		case EColliderType.Capsule:
		{
			ColliderStreaming.CapsuleColliderCount++;
			CapsuleCollider obj4 = collider as CapsuleCollider;
			obj4.center = data.colliderInfo2.center;
			obj4.radius = data.colliderInfo2.radius;
			obj4.height = data.colliderInfo2.height;
			obj4.direction = data.colliderInfo2.direction;
			break;
		}
		default:
		{
			collider.transform.localScale = Vector3.one;
			bool convex = data.colliderInfo2.convex;
			if (!convex && collider.isTrigger)
			{
				collider.isTrigger = false;
			}
			MeshCollider obj = collider as MeshCollider;
			obj.sharedMesh = data.colliderMesh;
			obj.convex = convex;
			ColliderStreaming.MeshColliderCount++;
			break;
		}
		}
		SetCollisionSoundTagAudioData(data.colliderInfo2.eventNameEnterIndex, data.colliderInfo2.eventNameExitIndex, data.colliderInfo2.groupNameEnterIndex, data.colliderInfo2.groupNameExitIndex, data.colliderInfo2.stateNameEnterIndex, data.colliderInfo2.stateNameExitIndex, data.colliderInfo2.auxBusNameEnterIndex, data.colliderInfo2.auxBusNameExitIndex, component, m_configData2);
		int layer = data.colliderInfo2.layer;
		layer = ((layer != 14) ? layer : 0);
		collider.gameObject.layer = layer;
		Transform transform = collider.transform;
		transform.localPosition = data.colliderInfo2.position;
		transform.eulerAngles = data.colliderInfo2.eulerAngles;
		transform.localScale = data.colliderInfo2.lossyScale;
		collider.isTrigger = data.colliderInfo2.isTrigger;
		component.isTerrain = data.colliderInfo2.isTerrain;
		byte soundNameIndex = data.colliderInfo2.soundNameIndex;
		component.SoundNameVString = m_configData2.GetSoundName(soundNameIndex);
		EColliderDefinitionType colliderCategory = data.colliderInfo2.colliderCategory;
		component.SetColliderType(colliderCategory);
		component.collisionForceBehavior = data.colliderInfo2.collisionForceBehavior;
		collider.enabled = true;
		data.callback?.Invoke();
	}

	private void SetCollisionSoundTagAudioData(byte eventNameEnterIndex, byte eventNameExitIndex, byte groupNameEnterIndex, byte groupNameExitIndex, byte stateNameEnterIndex, byte stateNameExitIndex, byte auxBusNameEnterIndex, byte auxBusNameExitIndex, CollisionSoundTag collisionSoundTag, ColliderConfigData2SOData configData2)
	{
		SetSingleAudioData(configData2.GetSoundName(eventNameEnterIndex), WwiseTriggerType.OnTriggerEnter, collisionSoundTag, TriggerAudioDataType.EventName);
		SetSingleAudioData(configData2.GetSoundName(eventNameExitIndex), WwiseTriggerType.OnTriggerExit, collisionSoundTag, TriggerAudioDataType.EventName);
		SetSingleAudioData(configData2.GetSoundName(groupNameEnterIndex), WwiseTriggerType.OnTriggerEnter, collisionSoundTag, TriggerAudioDataType.GroupName);
		SetSingleAudioData(configData2.GetSoundName(groupNameExitIndex), WwiseTriggerType.OnTriggerExit, collisionSoundTag, TriggerAudioDataType.GroupName);
		SetSingleAudioData(configData2.GetSoundName(stateNameEnterIndex), WwiseTriggerType.OnTriggerEnter, collisionSoundTag, TriggerAudioDataType.SateName);
		SetSingleAudioData(configData2.GetSoundName(stateNameExitIndex), WwiseTriggerType.OnTriggerExit, collisionSoundTag, TriggerAudioDataType.SateName);
		SetSingleAudioData(configData2.GetSoundName(auxBusNameEnterIndex), WwiseTriggerType.OnTriggerEnter, collisionSoundTag, TriggerAudioDataType.AuxBus);
		SetSingleAudioData(configData2.GetSoundName(auxBusNameExitIndex), WwiseTriggerType.OnTriggerExit, collisionSoundTag, TriggerAudioDataType.AuxBus);
	}

	private void SetSingleAudioData(VString nameVString, WwiseTriggerType triggerType, CollisionSoundTag tag, TriggerAudioDataType type)
	{
		if (nameVString.isValid)
		{
			switch (triggerType)
			{
			case WwiseTriggerType.OnTriggerEnter:
				tag.AddTriggerEnterAudioData(type, nameVString);
				break;
			case WwiseTriggerType.OnTriggerExit:
				tag.AddTriggerExitAudioData(type, nameVString);
				break;
			}
		}
	}

	public void ReleaseColliderObject(Collider collider, EColliderType type)
	{
		if (collider == null)
		{
			return;
		}
		collider.enabled = false;
		if (m_streamSoundTags.TryGetValue(collider, out var value))
		{
			value.Reset();
		}
		m_streamSoundTags.Remove(collider);
		m_colliderPool[(uint)type].Push(collider);
		ColliderStreaming.ColliderCount--;
		if (!(collider is MeshCollider))
		{
			if (!(collider is CapsuleCollider))
			{
				if (!(collider is BoxCollider))
				{
					if (collider is SphereCollider)
					{
						ColliderStreaming.SphereColliderCount--;
					}
				}
				else
				{
					ColliderStreaming.BoxColliderCount--;
				}
			}
			else
			{
				ColliderStreaming.CapsuleColliderCount--;
			}
		}
		else
		{
			ColliderStreaming.MeshColliderCount--;
		}
	}

	public CollisionSoundTag GetSoundTagComponent(Collider collider)
	{
		if (!m_streamSoundTags.TryGetValue(collider, out var value))
		{
			return null;
		}
		return value;
	}

	public void ClearPools()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Stack<Collider>[] colliderPool = m_colliderPool;
		foreach (Stack<Collider> val in colliderPool)
		{
			Enumerator<Collider> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Collider current = enumerator.Current;
					if (current != null)
					{
						CoreUtils.Destroy(current.gameObject);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			val.Clear();
		}
	}

	public void Release()
	{
		UpdateUnloadingColliderObject(ignoreLimit: true);
		m_releaseColliderObjectQueue.Clear();
		m_packageColliderObjectQueue.Clear();
		m_streamSoundTags.Clear();
		ClearPools();
		while (m_obstacleColliderQueue.Count > 0)
		{
			Collider collider = m_obstacleColliderQueue.Dequeue();
			if (collider != null)
			{
				CoreUtils.Destroy(collider.gameObject);
			}
		}
		m_obstacleColliderQueue.Clear();
		m_totalMeshDataDic.Clear();
		m_configData2 = null;
		m_root = null;
		m_watch?.Stop();
		m_watch = null;
	}
}
