using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AsyncCapsulecastManager : Singleton<AsyncCapsulecastManager>
{
	public struct CapsulecastRequest
	{
		public int entityId;

		public Vector3 position;

		public float radius;

		public float height;

		public Vector3 velocity;

		public float requestTime;

		public Vector3 point1;

		public Vector3 point2;

		public Vector3 sweepDirection;

		public bool isVAT;

		public float checkDistance;
	}

	public struct CapsulecastResult
	{
		public int entityId;

		public bool hasHit;

		public Vector3 hitPoint;

		public Vector3 hitNormal;

		public float hitDistance;

		public float requestTime;
	}

	private const int kMaxBatchSize = 100;

	private const float kGroundCheckDistance = 5f;

	private const float kRadiusShrinkBias = 0.1f;

	private const float kMinRadiusAfterShrink = 0.1f;

	public static readonly LayerMask groundLayerMask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Terrain")) | (1 << LayerMask.NameToLayer("Home")) | (1 << LayerMask.NameToLayer("WorldUnit"));

	private Dictionary<int, CapsulecastRequest> _pendingRequests = new Dictionary<int, CapsulecastRequest>();

	private Dictionary<int, CapsulecastResult> _latestResults = new Dictionary<int, CapsulecastResult>();

	private JobHandle _currentJobHandle;

	private NativeList<SpherecastCommand> _currentCommands;

	private NativeList<RaycastHit> _currentResults;

	private List<int> _currentEntityIds = new List<int>();

	private List<float> _currentRequestTimes = new List<float>();

	private bool _isProcessingJob;

	private QueryParameters _queryParameters;

	private readonly LiteTimer _updateTimer = new LiteTimer();

	private List<CapsulecastRequest> _requestsToProcessCache = new List<CapsulecastRequest>();

	private List<int> _entityIdsInBatchCache = new List<int>();

	public override void Initialize(Options options = null)
	{
		_queryParameters = new QueryParameters
		{
			hitTriggers = QueryTriggerInteraction.Ignore,
			layerMask = groundLayerMask
		};
		if (!_currentCommands.IsCreated)
		{
			_currentCommands = NativeTagFactory.CreateList<SpherecastCommand>(100, Allocator.Persistent, "AsyncCapsulecastManager");
		}
		if (!_currentResults.IsCreated)
		{
			_currentResults = NativeTagFactory.CreateList<RaycastHit>(100, Allocator.Persistent, "AsyncCapsulecastManager");
		}
	}

	public override void EnterGame()
	{
		_pendingRequests = new Dictionary<int, CapsulecastRequest>();
		_latestResults = new Dictionary<int, CapsulecastResult>();
		_currentEntityIds = new List<int>();
		_currentRequestTimes = new List<float>();
		_isProcessingJob = false;
		_updateTimer.OnReset();
		_queryParameters = new QueryParameters
		{
			hitTriggers = QueryTriggerInteraction.Ignore,
			layerMask = groundLayerMask
		};
		if (!_currentCommands.IsCreated)
		{
			_currentCommands = NativeTagFactory.CreateList<SpherecastCommand>(100, Allocator.Persistent, "AsyncCapsulecastManager");
		}
		if (!_currentResults.IsCreated)
		{
			_currentResults = NativeTagFactory.CreateList<RaycastHit>(100, Allocator.Persistent, "AsyncCapsulecastManager");
		}
		base.EnterGame();
	}

	public override void Start()
	{
	}

	public override void Update()
	{
		_updateTimer.Update(TimeManager.globalTimeAsDouble);
		if (_isProcessingJob && _currentJobHandle.IsCompleted)
		{
			try
			{
				CompleteCurrentJob();
			}
			catch (Exception ex)
			{
				MJLog.LogError("AsyncCapsulecastManager: 完成Job时发生错误: {0}", ex.ToString());
				CleanupCurrentJob();
				_isProcessingJob = false;
			}
		}
		if (!_isProcessingJob && _pendingRequests.Count > 0)
		{
			try
			{
				StartNewBatch();
			}
			catch (Exception ex2)
			{
				MJLog.LogError("StartNewBatch: 完成Job时发生错误: {0}", ex2.ToString());
			}
		}
	}

	public override void ExitGame()
	{
		ClearAllRequests();
		base.ExitGame();
	}

	public override void Dispose()
	{
		ClearAllRequests();
		base.Dispose();
	}

	public void RequestGroundCheck(int entityId, Vector3 position, Vector3 point1, Vector3 point2, Vector3 sweepDirection, float radius, float height, Vector3 velocity, float checkDistance = 0f)
	{
		CapsulecastRequest value = new CapsulecastRequest
		{
			entityId = entityId,
			position = position,
			radius = radius,
			height = height,
			velocity = velocity,
			requestTime = TimeManager.globalTime,
			point1 = point1,
			point2 = point2,
			sweepDirection = sweepDirection,
			isVAT = false,
			checkDistance = checkDistance
		};
		_pendingRequests.set_Item(entityId, value);
	}

	public void RequestGroundCheckVAT(int worldInstanceId, Vector3 position, Vector3 point1, Vector3 point2, Vector3 sweepDirection, float radius, float height, float castDist)
	{
		CapsulecastRequest value = new CapsulecastRequest
		{
			entityId = worldInstanceId,
			position = position,
			radius = radius,
			height = height,
			velocity = Vector3.zero,
			requestTime = TimeManager.globalTime,
			point1 = point1,
			point2 = point2,
			sweepDirection = sweepDirection,
			checkDistance = castDist,
			isVAT = true
		};
		_pendingRequests.set_Item(worldInstanceId, value);
	}

	public bool GetGroundCheckResult(int entityId, out CapsulecastResult result)
	{
		return _latestResults.TryGetValue(entityId, out result);
	}

	public void RemoveEntity(int entityId)
	{
		_pendingRequests.Remove(entityId);
		_latestResults.Remove(entityId);
	}

	public static bool isProcessingJob()
	{
		return Singleton<AsyncCapsulecastManager>.p_instance._isProcessingJob;
	}

	public static void RequestGroundCheckStatic(int entityId, Vector3 position, Vector3 point1, Vector3 point2, Vector3 sweepDirection, float radius, float height, Vector3 velocity, float checkDistance = 0f)
	{
		if (Singleton<AsyncCapsulecastManager>.p_instance != null)
		{
			Singleton<AsyncCapsulecastManager>.p_instance.RequestGroundCheck(entityId, position, point1, point2, sweepDirection, radius, height, velocity, checkDistance);
		}
	}

	public static void RequestGroundCheckVATStatic(int entityId, Vector3 position, Vector3 point1, Vector3 point2, Vector3 sweepDirection, float radius, float height, float castDist)
	{
		if (Singleton<AsyncCapsulecastManager>.p_instance != null)
		{
			Singleton<AsyncCapsulecastManager>.p_instance.RequestGroundCheckVAT(entityId, position, point1, point2, sweepDirection, radius, height, castDist);
		}
	}

	public static bool GetGroundCheckResultStatic(int entityId, out CapsulecastResult result)
	{
		if (Singleton<AsyncCapsulecastManager>.p_instance != null)
		{
			return Singleton<AsyncCapsulecastManager>.p_instance.GetGroundCheckResult(entityId, out result);
		}
		result = default;
		return false;
	}

	public static void RemoveEntityStatic(int entityId)
	{
		if (Singleton<AsyncCapsulecastManager>.p_instance != null)
		{
			Singleton<AsyncCapsulecastManager>.p_instance.RemoveEntity(entityId);
		}
	}

	private void ClearAllRequests()
	{
		if (_isProcessingJob)
		{
			_currentJobHandle.Complete();
			_isProcessingJob = false;
		}
		if (_currentCommands.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _currentCommands);
		}
		if (_currentResults.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _currentResults);
		}
		_pendingRequests?.Clear();
		_latestResults?.Clear();
		_currentEntityIds?.Clear();
		_currentRequestTimes?.Clear();
	}

	private void StartNewBatch()
	{
		if (_isProcessingJob || !_currentCommands.IsCreated || !_currentResults.IsCreated)
		{
			return;
		}
		if (_requestsToProcessCache == null)
		{
			_requestsToProcessCache = new List<CapsulecastRequest>(100);
		}
		else
		{
			_requestsToProcessCache.Clear();
		}
		_entityIdsInBatchCache.Clear();
		int num = 0;
		foreach (KeyValuePair<int, CapsulecastRequest> pendingRequest in _pendingRequests)
		{
			if (num >= 100)
			{
				break;
			}
			CapsulecastRequest value = pendingRequest.Value;
			Vector3 worldPosition = ((value.point1.y < value.point2.y) ? value.point1 : value.point2);
			if (!value.isVAT || WorldSceneManager.IsInCollisionArea(worldPosition))
			{
				_requestsToProcessCache.Add(value);
				_entityIdsInBatchCache.Add(pendingRequest.Key);
				num++;
			}
		}
		if (_requestsToProcessCache.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _requestsToProcessCache.Count; i++)
		{
			CapsulecastRequest capsulecastRequest = _requestsToProcessCache.get_Item(i);
			capsulecastRequest.radius = Math.Max(capsulecastRequest.radius - 0.1f, 0.1f);
			float distance = 5f + capsulecastRequest.checkDistance;
			Vector3 vector = ((capsulecastRequest.point1.y < capsulecastRequest.point2.y) ? capsulecastRequest.point1 : capsulecastRequest.point2);
			if (WorldSceneManager.IsInCollisionArea(vector))
			{
				SpherecastCommand value2 = new SpherecastCommand(vector, capsulecastRequest.radius, capsulecastRequest.sweepDirection, _queryParameters, distance);
				_currentCommands.Add(in value2);
				_currentResults.Add(default(RaycastHit));
				_currentEntityIds.Add(capsulecastRequest.isVAT ? (-capsulecastRequest.entityId) : capsulecastRequest.entityId);
				_currentRequestTimes.Add(capsulecastRequest.requestTime);
			}
		}
		try
		{
			_currentJobHandle = SpherecastCommand.ScheduleBatch(_currentCommands, _currentResults, 1);
			_isProcessingJob = true;
			foreach (int item in _entityIdsInBatchCache)
			{
				_pendingRequests.Remove(item);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("AsyncCapsulecastManager: ScheduleBatch 异常: {0}", ex.ToString());
			CleanupCurrentJob();
			_isProcessingJob = false;
		}
		finally
		{
			_entityIdsInBatchCache.Clear();
		}
	}

	private void CompleteCurrentJob()
	{
		if (!_isProcessingJob)
		{
			return;
		}
		_currentJobHandle.Complete();
		if (!_currentResults.IsCreated || !_currentCommands.IsCreated)
		{
			MJLog.LogError("AsyncCapsulecastManager: NativeArray未正确创建");
			CleanupCurrentJob();
			_isProcessingJob = false;
			return;
		}
		if (_currentResults.Length != _currentEntityIds.Count || _currentResults.Length != _currentRequestTimes.Count)
		{
			MJLog.LogError("AsyncCapsulecastManager: 结果数量不匹配，Results: {0}, EntityIds: {1}, RequestTimes: {2}", _currentResults.Length, _currentEntityIds.Count, _currentRequestTimes.Count);
			CleanupCurrentJob();
			_isProcessingJob = false;
			return;
		}
		for (int i = 0; i < _currentResults.Length; i++)
		{
			int num = _currentEntityIds.get_Item(i);
			RaycastHit raycastHit = _currentResults.get_Item(i);
			CapsulecastResult capsulecastResult = new CapsulecastResult
			{
				entityId = num,
				hasHit = (raycastHit.collider != null),
				hitPoint = raycastHit.point,
				hitNormal = raycastHit.normal,
				hitDistance = raycastHit.distance,
				requestTime = _currentRequestTimes.get_Item(i)
			};
			bool flag = false;
			if (capsulecastResult.hasHit)
			{
				CollisionSoundTag component = WorldSceneManager.GetSoundTagComponent(raycastHit.collider);
				if (component == null)
				{
					raycastHit.collider.TryGetComponent<CollisionSoundTag>(out component);
				}
				if ((bool)component && ((component.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) > ECollisionForceBehavior.NoForceBehavior || (component.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) > ECollisionForceBehavior.NoForceBehavior))
				{
					flag = true;
					capsulecastResult.hitNormal = Vector3.up;
				}
			}
			WorldInstance instanceComp;
			if (num > 0)
			{
				if (capsulecastResult.hasHit)
				{
					float y = raycastHit.point.y;
					AliveEntity aliveEntity = EntityManager.GetAliveEntity(num)?.GetEntity<AliveEntity>();
					if (aliveEntity != null)
					{
						Vector3 updatedPosition = aliveEntity.characterMovement.updatedPosition;
						if (flag && y + aliveEntity.characterMovement.GetFootOffset().y > updatedPosition.y)
						{
							continue;
						}
						float radius = aliveEntity.characterMovement.radius;
						float num2 = TimeManager.globalTime - capsulecastResult.requestTime;
						float num3 = aliveEntity.characterMovement.velocity.magnitude * num2;
						float num4 = Mathf.Max(2f * radius, num3 + radius);
						if ((raycastHit.point - updatedPosition).toXZ().sqrMagnitude > num4 * num4)
						{
							continue;
						}
						updatedPosition.y = y + aliveEntity.characterMovement.GetFootOffset().y;
						if (capsulecastResult.hitNormal.y < 0.9f)
						{
							Vector3 vector = Vector3.Cross(capsulecastResult.hitNormal, Vector3.Cross(aliveEntity.characterMovement.velocity.normalized, capsulecastResult.hitNormal));
							updatedPosition.y += aliveEntity.characterMovement.velocity.magnitude * _updateTimer.deltaTime * 0.5f * vector.y;
						}
						aliveEntity.characterMovement.SetNpcGroundPosition(updatedPosition, capsulecastResult.hitNormal);
						if (Macro.LOGIC_MAX_FRAMERATE > 0f && aliveEntity is WorldEntity { worldData: not null } worldEntity)
						{
							ulong worldUnitId = worldEntity.worldData.worldUnitId;
							if (worldUnitId != 0)
							{
								(AzurWorld.worldUnitMgr?.GetWorldUnit(worldUnitId))?.RecordGroundCorrection(updatedPosition);
							}
						}
					}
				}
			}
			else if (AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(-num, out instanceComp) && instanceComp is VATInstance vATInstance && capsulecastResult.hasHit)
			{
				float num5 = (AzurWorld.worldUnitMgr?.GetWorldUnit(vATInstance.worldUnitID))?.logicPosition.y ?? vATInstance.transform.position.y;
				if (flag && capsulecastResult.hitPoint.y + 0.1f > num5)
				{
					continue;
				}
				vATInstance.UpdateGroundPos(capsulecastResult);
			}
			_latestResults.set_Item(num, capsulecastResult);
		}
		CleanupCurrentJob();
		_isProcessingJob = false;
	}

	private void CleanupCurrentJob()
	{
		if (_currentCommands.IsCreated)
		{
			_currentCommands.Clear();
		}
		if (_currentResults.IsCreated)
		{
			_currentResults.Clear();
		}
		_currentEntityIds.Clear();
		_currentRequestTimes.Clear();
	}
}
