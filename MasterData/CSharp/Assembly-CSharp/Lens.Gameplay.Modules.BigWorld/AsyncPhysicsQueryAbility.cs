using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AsyncPhysicsQueryAbility : IClass
{
	public enum EPhysicsQueryType
	{
		Raycast,
		Capsulecast,
		Spherecast,
		Boxcast
	}

	[Serializable]
	public struct PhysicsQueryRequest
	{
		public int requestId;

		public EPhysicsQueryType queryType;

		public Vector3 origin;

		public Vector3 direction;

		public float distance;

		public QueryParameters queryParams;

		public Ray ray;

		public Vector3 point1;

		public Vector3 point2;

		public float capsuleRadius;

		public float sphereRadius;

		public Vector3 halfExtents;

		public Quaternion orientation;

		public object userData;

		public int requestFrame;

		public int tag;
	}

	[Serializable]
	public struct PhysicsQueryResult
	{
		public int requestId;

		public EPhysicsQueryType queryType;

		public bool hasHit;

		public RaycastHit hitInfo;

		public object userData;

		public int resultFrame;

		public bool isValid;

		public int tag;
	}

	public class FrameData
	{
		public Dictionary<EPhysicsQueryType, List<int>> requestIndices = new Dictionary<EPhysicsQueryType, List<int>>();

		public bool isProcessing;

		public Dictionary<int, PhysicsQueryRequest> pendingRequests = new Dictionary<int, PhysicsQueryRequest>();

		public Dictionary<int, PhysicsQueryResult> m_frameResults = new Dictionary<int, PhysicsQueryResult>();

		public JobHandle jobHandle;

		public Dictionary<EPhysicsQueryType, NativeArray<RaycastCommand>> raycastCommands = new Dictionary<EPhysicsQueryType, NativeArray<RaycastCommand>>();

		public Dictionary<EPhysicsQueryType, NativeArray<CapsulecastCommand>> capsuleCommands = new Dictionary<EPhysicsQueryType, NativeArray<CapsulecastCommand>>();

		public Dictionary<EPhysicsQueryType, NativeArray<SpherecastCommand>> sphereCommands = new Dictionary<EPhysicsQueryType, NativeArray<SpherecastCommand>>();

		public Dictionary<EPhysicsQueryType, NativeArray<BoxcastCommand>> boxCommands = new Dictionary<EPhysicsQueryType, NativeArray<BoxcastCommand>>();

		public Dictionary<EPhysicsQueryType, NativeArray<RaycastHit>> nativeResults = new Dictionary<EPhysicsQueryType, NativeArray<RaycastHit>>();

		public int m_nextRequestId = 1;

		public bool m_disposed;

		public int frameNumber;

		public Vector3 topHitPoint;

		public Vector3 position;

		public EventListHandler<PhysicsQueryResult> OnRequestCompleted = new EventListHandler<PhysicsQueryResult>();

		public EventListHandler<FrameData> OnFrameCompleted = new EventListHandler<FrameData>();

		public void Clear()
		{
			requestIndices.Clear();
			pendingRequests.Clear();
			m_frameResults.Clear();
			isProcessing = false;
			OnRequestCompleted.Clear();
			OnFrameCompleted.Clear();
			CleanupNativeData();
			frameNumber = 0;
			topHitPoint = Vector3.zero;
			position = Vector3.zero;
			m_disposed = true;
			m_nextRequestId = 1;
		}

		public void CleanupNativeData()
		{
			foreach (EPhysicsQueryType key in raycastCommands.Keys)
			{
				NativeArray<RaycastCommand> arr = raycastCommands.get_Item(key);
				if (arr.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
				}
			}
			foreach (EPhysicsQueryType key2 in capsuleCommands.Keys)
			{
				NativeArray<CapsulecastCommand> arr2 = capsuleCommands.get_Item(key2);
				if (arr2.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
				}
			}
			foreach (EPhysicsQueryType key3 in sphereCommands.Keys)
			{
				NativeArray<SpherecastCommand> arr3 = sphereCommands.get_Item(key3);
				if (arr3.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr3);
				}
			}
			foreach (EPhysicsQueryType key4 in boxCommands.Keys)
			{
				NativeArray<BoxcastCommand> arr4 = boxCommands.get_Item(key4);
				if (arr4.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr4);
				}
			}
			foreach (EPhysicsQueryType key5 in nativeResults.Keys)
			{
				NativeArray<RaycastHit> arr5 = nativeResults.get_Item(key5);
				if (arr5.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref arr5);
				}
			}
			raycastCommands.Clear();
			capsuleCommands.Clear();
			sphereCommands.Clear();
			boxCommands.Clear();
			nativeResults.Clear();
		}
	}

	public LayerMask defaultLayerMask = -1;

	private FrameData m_currentFrame;

	private Dictionary<int, FrameData> m_frameDataCache = new Dictionary<int, FrameData>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public FrameData GetOrCreateFrameData(int frameNumber)
	{
		if (m_frameDataCache.TryGetValue(frameNumber, out var value))
		{
			return value;
		}
		FrameData frameData = new FrameData
		{
			frameNumber = frameNumber
		};
		m_frameDataCache.set_Item(frameNumber, frameData);
		return frameData;
	}

	public FrameData GetFrameData(int frameNumber)
	{
		if (m_frameDataCache.TryGetValue(frameNumber, out var value))
		{
			return value;
		}
		return null;
	}

	public int AddRaycastQuery(Vector3 origin, Vector3 direction, float distance, LayerMask layerMask = default(LayerMask), int tag = 0, object userData = null)
	{
		if (!m_frameDataCache.TryGetValue(TimeManager.frameCount, out var value))
		{
			value = new FrameData();
			value.frameNumber = TimeManager.frameCount;
			m_frameDataCache.Add(TimeManager.frameCount, value);
		}
		if (value.m_disposed)
		{
			return -1;
		}
		if ((int)layerMask == 0)
		{
			layerMask = defaultLayerMask;
		}
		PhysicsQueryRequest value2 = new PhysicsQueryRequest
		{
			requestId = value.m_nextRequestId++,
			queryType = EPhysicsQueryType.Raycast,
			origin = origin,
			direction = direction.normalized,
			distance = distance,
			queryParams = new QueryParameters(layerMask, hitMultipleFaces: false, QueryTriggerInteraction.Ignore),
			ray = new Ray(origin, direction.normalized),
			tag = tag,
			userData = userData
		};
		value.pendingRequests.set_Item(value2.requestId, value2);
		return value2.requestId;
	}

	public int AddCapsulecastQuery(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float distance, LayerMask layerMask = default(LayerMask), object userData = null)
	{
		if (!m_frameDataCache.TryGetValue(TimeManager.frameCount, out var value))
		{
			value = new FrameData();
			value.frameNumber = TimeManager.frameCount;
			m_frameDataCache.Add(TimeManager.frameCount, value);
		}
		if (value.m_disposed)
		{
			return -1;
		}
		if ((int)layerMask == 0)
		{
			layerMask = defaultLayerMask;
		}
		PhysicsQueryRequest value2 = new PhysicsQueryRequest
		{
			requestId = value.m_nextRequestId++,
			queryType = EPhysicsQueryType.Capsulecast,
			origin = (point1 + point2) * 0.5f,
			direction = direction.normalized,
			distance = distance,
			queryParams = new QueryParameters(layerMask, hitMultipleFaces: false, QueryTriggerInteraction.Ignore),
			point1 = point1,
			point2 = point2,
			capsuleRadius = radius,
			userData = userData
		};
		value.pendingRequests.set_Item(value2.requestId, value2);
		return value2.requestId;
	}

	public int AddSpherecastQuery(Vector3 origin, float radius, Vector3 direction, float distance, LayerMask layerMask = default(LayerMask), object userData = null)
	{
		if (!m_frameDataCache.TryGetValue(TimeManager.frameCount, out var value))
		{
			value = new FrameData();
			value.frameNumber = TimeManager.frameCount;
			m_frameDataCache.Add(TimeManager.frameCount, value);
		}
		if (value.m_disposed)
		{
			return -1;
		}
		if ((int)layerMask == 0)
		{
			layerMask = defaultLayerMask;
		}
		PhysicsQueryRequest value2 = new PhysicsQueryRequest
		{
			requestId = value.m_nextRequestId++,
			queryType = EPhysicsQueryType.Spherecast,
			origin = origin,
			direction = direction.normalized,
			distance = distance,
			queryParams = new QueryParameters(layerMask, hitMultipleFaces: false, QueryTriggerInteraction.Ignore),
			sphereRadius = radius,
			userData = userData
		};
		value.pendingRequests.set_Item(value2.requestId, value2);
		return value2.requestId;
	}

	public int AddBoxcastQuery(Vector3 center, Vector3 halfExtents, Vector3 direction, float distance, Quaternion orientation = default(Quaternion), LayerMask layerMask = default(LayerMask), object userData = null)
	{
		if (!m_frameDataCache.TryGetValue(TimeManager.frameCount, out var value))
		{
			value = new FrameData();
			value.frameNumber = TimeManager.frameCount;
			m_frameDataCache.Add(TimeManager.frameCount, value);
		}
		if (value.m_disposed)
		{
			return -1;
		}
		if ((int)layerMask == 0)
		{
			layerMask = defaultLayerMask;
		}
		if (orientation == default(Quaternion))
		{
			orientation = Quaternion.identity;
		}
		PhysicsQueryRequest value2 = new PhysicsQueryRequest
		{
			requestId = value.m_nextRequestId++,
			queryType = EPhysicsQueryType.Boxcast,
			origin = center,
			direction = direction.normalized,
			distance = distance,
			queryParams = new QueryParameters(layerMask, hitMultipleFaces: false, QueryTriggerInteraction.Ignore),
			halfExtents = halfExtents,
			orientation = orientation,
			userData = userData
		};
		value.pendingRequests.set_Item(value2.requestId, value2);
		return value2.requestId;
	}

	public void Update()
	{
		if ((m_currentFrame == null || m_currentFrame.m_disposed) && (!m_frameDataCache.TryGetValue(TimeManager.frameCount, out m_currentFrame) || m_currentFrame.m_disposed))
		{
			return;
		}
		if (m_currentFrame.isProcessing && m_currentFrame.jobHandle.IsCompleted)
		{
			try
			{
				CompleteCurrentFrame();
			}
			catch (Exception ex)
			{
				MJLog.LogError("AsyncPhysicsQueryAbility: 完成帧时发生错误: {0}", ex, ELogModule.EntityMove);
				HandleFrameError("帧完成时发生异常: " + ex.Message);
			}
		}
		if (m_currentFrame != null && !m_currentFrame.isProcessing && m_currentFrame.pendingRequests.Count > 0)
		{
			StartFrameProcessing();
		}
	}

	public bool GetResult(int requestId, out PhysicsQueryResult result)
	{
		return m_currentFrame.m_frameResults.TryGetValue(requestId, out result);
	}

	public bool RemoveRequest(int requestId)
	{
		bool result = m_currentFrame.pendingRequests.Remove(requestId);
		m_currentFrame.m_frameResults.Remove(requestId);
		return result;
	}

	public void ClearAll()
	{
		if (!m_currentFrame.m_disposed)
		{
			if (m_currentFrame.isProcessing)
			{
				m_currentFrame.jobHandle.Complete();
			}
			m_currentFrame.Clear();
		}
	}

	public string GetStatusInfo()
	{
		return $"待处理请求: {m_currentFrame.pendingRequests.Count}, 帧结果: {m_currentFrame.m_frameResults.Count}, " + $"正在处理: {m_currentFrame.isProcessing}";
	}

	public bool IsProcessing()
	{
		return m_currentFrame.isProcessing;
	}

	private void StartFrameProcessing()
	{
		m_frameDataCache.TryGetValue(TimeManager.frameCount, out var value);
		if (value.isProcessing || value.pendingRequests.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, PhysicsQueryRequest> pendingRequest in value.pendingRequests)
		{
			PhysicsQueryRequest value2 = pendingRequest.Value;
			if (!value.requestIndices.ContainsKey(value2.queryType))
			{
				value.requestIndices.set_Item(value2.queryType, new List<int>());
			}
			value.requestIndices.get_Item(value2.queryType).Add(pendingRequest.Key);
		}
		try
		{
			PrepareJobCommands();
			StartAsyncJobs();
			value.isProcessing = true;
			MJLog.LogError("帧号： {0}  AsyncPhysicsQueryAbility: 开始处理帧，包含 {1} 个请求", TimeManager.frameCount, value.pendingRequests.Count, ELogModule.EntityMove);
		}
		catch (Exception ex)
		{
			MJLog.LogError("AsyncPhysicsQueryAbility: 开始处理帧时发生错误: {0}", ex, ELogModule.EntityMove);
			HandleFrameError("开始处理帧时发生异常: " + ex.Message);
		}
	}

	private void PrepareJobCommands()
	{
		foreach (EPhysicsQueryType key in m_currentFrame.requestIndices.Keys)
		{
			List<int> list = m_currentFrame.requestIndices.get_Item(key);
			if (list.Count != 0)
			{
				switch (key)
				{
				case EPhysicsQueryType.Raycast:
					PrepareRaycastCommands(list);
					break;
				case EPhysicsQueryType.Capsulecast:
					PrepareCapsulecastCommands(list);
					break;
				case EPhysicsQueryType.Spherecast:
					PrepareSpherecastCommands(list);
					break;
				case EPhysicsQueryType.Boxcast:
					PrepareBoxcastCommands(list);
					break;
				}
			}
		}
	}

	private void PrepareRaycastCommands(List<int> indices)
	{
		NativeArray<RaycastCommand> value = NativeTagFactory.CreateArray<RaycastCommand>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		NativeArray<RaycastHit> value2 = NativeTagFactory.CreateArray<RaycastHit>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		for (int i = 0; i < indices.Count; i++)
		{
			PhysicsQueryRequest physicsQueryRequest = m_currentFrame.pendingRequests.get_Item(indices.get_Item(i));
			value.set_Item(i, new RaycastCommand(physicsQueryRequest.ray.origin, physicsQueryRequest.ray.direction, physicsQueryRequest.queryParams, physicsQueryRequest.distance));
		}
		m_currentFrame.raycastCommands.set_Item(EPhysicsQueryType.Raycast, value);
		m_currentFrame.nativeResults.set_Item(EPhysicsQueryType.Raycast, value2);
	}

	private void PrepareCapsulecastCommands(List<int> indices)
	{
		NativeArray<CapsulecastCommand> value = NativeTagFactory.CreateArray<CapsulecastCommand>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		NativeArray<RaycastHit> value2 = NativeTagFactory.CreateArray<RaycastHit>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		for (int i = 0; i < indices.Count; i++)
		{
			PhysicsQueryRequest physicsQueryRequest = m_currentFrame.pendingRequests.get_Item(indices.get_Item(i));
			value.set_Item(i, new CapsulecastCommand(physicsQueryRequest.point1, physicsQueryRequest.point2, physicsQueryRequest.capsuleRadius, physicsQueryRequest.direction, physicsQueryRequest.queryParams, physicsQueryRequest.distance));
		}
		m_currentFrame.capsuleCommands.set_Item(EPhysicsQueryType.Capsulecast, value);
		m_currentFrame.nativeResults.set_Item(EPhysicsQueryType.Capsulecast, value2);
	}

	private void PrepareSpherecastCommands(List<int> indices)
	{
		NativeArray<SpherecastCommand> value = NativeTagFactory.CreateArray<SpherecastCommand>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		NativeArray<RaycastHit> value2 = NativeTagFactory.CreateArray<RaycastHit>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		for (int i = 0; i < indices.Count; i++)
		{
			PhysicsQueryRequest physicsQueryRequest = m_currentFrame.pendingRequests.get_Item(indices.get_Item(i));
			value.set_Item(i, new SpherecastCommand(physicsQueryRequest.origin, physicsQueryRequest.sphereRadius, physicsQueryRequest.direction, physicsQueryRequest.queryParams, physicsQueryRequest.distance));
		}
		m_currentFrame.sphereCommands.set_Item(EPhysicsQueryType.Spherecast, value);
		m_currentFrame.nativeResults.set_Item(EPhysicsQueryType.Spherecast, value2);
	}

	private void PrepareBoxcastCommands(List<int> indices)
	{
		NativeArray<BoxcastCommand> value = NativeTagFactory.CreateArray<BoxcastCommand>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		NativeArray<RaycastHit> value2 = NativeTagFactory.CreateArray<RaycastHit>(indices.Count, Allocator.Persistent, "AsyncPhysicsQueryAbility");
		for (int i = 0; i < indices.Count; i++)
		{
			PhysicsQueryRequest physicsQueryRequest = m_currentFrame.pendingRequests.get_Item(indices.get_Item(i));
			value.set_Item(i, new BoxcastCommand(physicsQueryRequest.origin, physicsQueryRequest.halfExtents, physicsQueryRequest.orientation, physicsQueryRequest.direction, physicsQueryRequest.queryParams, physicsQueryRequest.distance));
		}
		m_currentFrame.boxCommands.set_Item(EPhysicsQueryType.Boxcast, value);
		m_currentFrame.nativeResults.set_Item(EPhysicsQueryType.Boxcast, value2);
	}

	private void StartAsyncJobs()
	{
		List<JobHandle> list = new List<JobHandle>();
		foreach (EPhysicsQueryType key in m_currentFrame.requestIndices.Keys)
		{
			switch (key)
			{
			case EPhysicsQueryType.Raycast:
				if (m_currentFrame.raycastCommands.ContainsKey(key))
				{
					JobHandle item4 = RaycastCommand.ScheduleBatch(m_currentFrame.raycastCommands.get_Item(key), m_currentFrame.nativeResults.get_Item(key), 1);
					list.Add(item4);
				}
				break;
			case EPhysicsQueryType.Capsulecast:
				if (m_currentFrame.capsuleCommands.ContainsKey(key))
				{
					JobHandle item2 = CapsulecastCommand.ScheduleBatch(m_currentFrame.capsuleCommands.get_Item(key), m_currentFrame.nativeResults.get_Item(key), 1);
					list.Add(item2);
				}
				break;
			case EPhysicsQueryType.Spherecast:
				if (m_currentFrame.sphereCommands.ContainsKey(key))
				{
					JobHandle item3 = SpherecastCommand.ScheduleBatch(m_currentFrame.sphereCommands.get_Item(key), m_currentFrame.nativeResults.get_Item(key), 1);
					list.Add(item3);
				}
				break;
			case EPhysicsQueryType.Boxcast:
				if (m_currentFrame.boxCommands.ContainsKey(key))
				{
					JobHandle item = BoxcastCommand.ScheduleBatch(m_currentFrame.boxCommands.get_Item(key), m_currentFrame.nativeResults.get_Item(key), 1);
					list.Add(item);
				}
				break;
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		if (list.Count == 1)
		{
			m_currentFrame.jobHandle = list.get_Item(0);
			return;
		}
		NativeArray<JobHandle> arr = NativeTagFactory.CreateArray<JobHandle>(list.Count, Allocator.Temp, "AsyncPhysicsQueryAbility");
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				arr.set_Item(i, list.get_Item(i));
			}
			m_currentFrame.jobHandle = JobHandle.CombineDependencies(arr);
		}
		finally
		{
			if (arr.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
			}
		}
	}

	private void CompleteCurrentFrame()
	{
		if (m_currentFrame.isProcessing)
		{
			m_currentFrame.jobHandle.Complete();
			ProcessFrameResults();
			m_currentFrame.OnFrameCompleted.Invoke(m_currentFrame);
			m_currentFrame.isProcessing = false;
			MJLog.LogError("帧号： {0}  AsyncPhysicsQueryAbility: 帧处理完成，处理了 {1} 个结果", m_currentFrame.frameNumber, m_currentFrame.m_frameResults.Count, ELogModule.EntityMove);
			m_currentFrame.Clear();
			m_frameDataCache.Remove(m_currentFrame.frameNumber);
			m_currentFrame = null;
			m_frameDataCache.TryGetValue(TimeManager.frameCount, out m_currentFrame);
		}
	}

	private void ProcessFrameResults()
	{
		m_currentFrame.m_frameResults.Clear();
		foreach (EPhysicsQueryType key2 in m_currentFrame.requestIndices.Keys)
		{
			List<int> list = m_currentFrame.requestIndices.get_Item(key2);
			if (m_currentFrame.nativeResults.ContainsKey(key2))
			{
				NativeArray<RaycastHit> nativeArray = m_currentFrame.nativeResults.get_Item(key2);
				for (int i = 0; i < list.Count; i++)
				{
					int key = list.get_Item(i);
					PhysicsQueryRequest physicsQueryRequest = m_currentFrame.pendingRequests.get_Item(key);
					RaycastHit hitInfo = nativeArray.get_Item(i);
					PhysicsQueryResult value = new PhysicsQueryResult
					{
						requestId = physicsQueryRequest.requestId,
						queryType = physicsQueryRequest.queryType,
						hasHit = (hitInfo.collider != null),
						hitInfo = hitInfo,
						userData = physicsQueryRequest.userData,
						tag = physicsQueryRequest.tag,
						isValid = true
					};
					m_currentFrame.m_frameResults.set_Item(value.requestId, value);
					m_currentFrame.OnRequestCompleted?.Invoke(value);
				}
			}
		}
	}

	private void HandleFrameError(string errorMessage)
	{
		MJLog.LogError("AsyncPhysicsQueryAbility: 帧处理错误: {0}", errorMessage, ELogModule.EntityMove);
		m_currentFrame.isProcessing = false;
		m_currentFrame.CleanupNativeData();
		m_currentFrame.Clear();
		m_frameDataCache.Remove(m_currentFrame.frameNumber);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (m_currentFrame != null && !m_currentFrame.m_disposed)
		{
			if (disposing)
			{
				ClearAll();
			}
			m_currentFrame.m_disposed = true;
			MJLog.LogError("AsyncPhysicsQueryAbility 已释放", ELogModule.DpsRecord);
		}
		if (m_frameDataCache.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, FrameData> item in m_frameDataCache)
		{
			item.Value.Clear();
		}
		m_frameDataCache.Clear();
	}

	public void OnReset()
	{
		Dispose();
	}
}
