using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Pathfinding;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

internal sealed class AITypedRouteExecutor
{
	private enum EExecutionState
	{
		None,
		BuildingPath,
		FollowingPoints,
		PreparingJump,
		Jumping,
		ValidatingLanding,
		Completed,
		Failed,
		Canceled
	}

	private sealed class ExecutionSegment
	{
		public EWorldPathSegmentType Type;

		public int RouteIndex;

		public readonly List<Vector3> NavPoints = new List<Vector3>();

		public WorldPathWaypoint JumpLanding;
	}

	private readonly struct FailureContext
	{
		private readonly int m_entityId;

		private readonly int m_requestId;

		private readonly int m_segmentIndex;

		private readonly int m_routeIndex;

		private readonly int m_targetRouteIndex;

		private readonly Vector3 m_start;

		private readonly Vector3 m_end;

		private readonly bool m_hasTarget;

		private readonly float m_horizontalDelta;

		private readonly float m_verticalDelta;

		private readonly EAITypedRouteFailReason m_reason;

		private readonly string m_details;

		public FailureContext(int entityId, int requestId, int segmentIndex, int routeIndex, int targetRouteIndex, Vector3 start, Vector3 end, bool hasTarget, EAITypedRouteFailReason reason, string details)
		{
			m_entityId = entityId;
			m_requestId = requestId;
			m_segmentIndex = segmentIndex;
			m_routeIndex = routeIndex;
			m_targetRouteIndex = targetRouteIndex;
			m_start = start;
			m_end = end;
			m_hasTarget = hasTarget;
			Vector3 vector = start - end;
			m_horizontalDelta = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
			m_verticalDelta = Mathf.Abs(vector.y);
			m_reason = reason;
			m_details = details;
		}

		public override string ToString()
		{
			string text = $"entity:{m_entityId} request:{m_requestId} segment:{m_segmentIndex} " + $"route:{m_routeIndex} start:{m_start} end:{m_end}";
			if (m_hasTarget)
			{
				text = text + $" targetRoute:{m_targetRouteIndex} horizontalDelta:{m_horizontalDelta:F3} " + $"verticalDelta:{m_verticalDelta:F3}";
			}
			text += $" reason:{m_reason}";
			if (!string.IsNullOrEmpty(m_details))
			{
				text = text + " details:[" + m_details + "]";
			}
			return text;
		}
	}

	private const float AnchorProjectionTolerance = 10f;

	private const float NavSegmentArrivalTolerance = 0.5f;

	private const float JumpLaunchHorizontalTolerance = 3f;

	private const float JumpLaunchVerticalTolerance = 3f;

	private const float JumpLandingHorizontalTolerance = 3f;

	private const float JumpLandingVerticalTolerance = 3f;

	private const float JumpPrepareTimeout = 0.25f;

	private const float JumpSnapMaxDistance = 3f;

	private const float JumpWatchdogGraceTime = 0.5f;

	private const float DefaultReachDistance = 0.3f;

	private const float InitialProjectedPointMaxDistance = 2f;

	private const float PreJumpReachDistance = 2.5f;

	private const float DefaultCustomMoveSpeed = 5f;

	private const float DefaultWalkSpeedRatio = 0.2f;

	private const string RunWorldStateName = "Run_World";

	private readonly List<WorldPathWaypoint> m_route = new List<WorldPathWaypoint>();

	private readonly List<ExecutionSegment> m_segments = new List<ExecutionSegment>();

	private EntityHandle m_entity;

	private readonly AITypedRoutePointFollower m_follower = new AITypedRoutePointFollower();

	private readonly AITypedRouteSplineBuilder m_spline = new AITypedRouteSplineBuilder();

	private readonly HashSet<int> m_fallbackRoutes = new HashSet<int>();

	private readonly HashSet<int> m_landingFallbackRoutes = new HashSet<int>();

	private readonly Collider[] m_overlaps = new Collider[32];

	private float m_sampleSpacing;

	private float m_curveDeviation;

	private float m_moveSpeed;

	private string m_fallbackReason;

	private EExecutionState m_state;

	private Action m_onArrived;

	private Action<EAITypedRouteFailReason> m_onFailed;

	private int m_nextRequestId;

	private int m_currentRequestId;

	private int m_requestGeneration;

	private int m_pathGeneration;

	private int m_jumpGeneration;

	private int m_buildRouteIndex;

	private int m_segmentIndex;

	private int m_graphIndex = -1;

	private float m_jumpPrepareElapsed;

	private float m_jumpElapsed;

	private float m_jumpTimeout;

	private bool m_ownsGuideJumpState;

	private bool m_restoreMovementDirection;

	private EMovementDirectionType m_previousMovementDirectionType;

	private bool m_restoreMoveSettings;

	private float m_previousMaxWalkSpeed;

	private bool m_previousOnWalk;

	private bool m_previousAnimatorWalk;

	private bool m_pendingFailure;

	private EAITypedRouteFailReason m_pendingFailReason;

	private bool m_ignoreY;

	private string m_explicitGraphName;

	public bool IsRunning
	{
		get
		{
			if (m_state != EExecutionState.BuildingPath && m_state != EExecutionState.FollowingPoints && m_state != EExecutionState.PreparingJump && m_state != EExecutionState.Jumping)
			{
				return m_state == EExecutionState.ValidatingLanding;
			}
			return true;
		}
	}

	public int CurrentRequestId => m_currentRequestId;

	private ExecutionSegment CurrentSegment
	{
		get
		{
			if (m_segmentIndex < 0 || m_segmentIndex >= m_segments.Count)
			{
				return null;
			}
			return m_segments.get_Item(m_segmentIndex);
		}
	}

	public void Init(EntityHandle entity)
	{
		m_entity = entity;
	}

	public int Start(IReadOnlyList<WorldPathWaypoint> route, Action onArrived, Action<EAITypedRouteFailReason> onFailed, bool ignoreY = false, EWorldMoveSpeedType moveSpeedType = EWorldMoveSpeedType.Run, float moveSpeed = 0f, string graphName = null, float pathSampleSpacing = 0.5f, float maxCurveDeviation = 1f)
	{
		CancelCurrent();
		m_currentRequestId = NextRequestId();
		int currentRequestId = m_currentRequestId;
		m_requestGeneration++;
		m_onArrived = onArrived;
		m_onFailed = onFailed;
		m_ignoreY = ignoreY;
		m_explicitGraphName = graphName;
		m_sampleSpacing = AITypedRouteSplineBuilder.ResolveSpacing(pathSampleSpacing);
		m_curveDeviation = AITypedRouteSplineBuilder.ResolveDeviation(maxCurveDeviation);
		m_fallbackRoutes.Clear();
		m_landingFallbackRoutes.Clear();
		m_pendingFailure = false;
		m_segmentIndex = 0;
		m_buildRouteIndex = 0;
		m_graphIndex = -1;
		m_route.Clear();
		m_segments.Clear();
		m_state = EExecutionState.None;
		if (route != null)
		{
			for (int i = 0; i < route.Count; i++)
			{
				m_route.Add(route.get_Item(i));
			}
		}
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid);
			return currentRequestId;
		}
		m_previousMovementDirectionType = aliveEntity.data.controlProperty.movementDirectionType;
		m_restoreMovementDirection = true;
		aliveEntity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		if (!ValidateRoute(out var reason, out var invalidIndex))
		{
			Fail(reason, invalidIndex);
			return currentRequestId;
		}
		ApplyMoveSettings(aliveEntity, moveSpeedType, moveSpeed);
		m_state = EExecutionState.BuildingPath;
		BuildNextRouteSegment(m_requestGeneration);
		return currentRequestId;
	}

	public void OnLateUpdate(float deltaTime)
	{
		if (m_pendingFailure)
		{
			DispatchPendingFailure();
		}
		else
		{
			if (!IsRunning)
			{
				return;
			}
			AliveEntity aliveEntity = GetAliveEntity();
			if (aliveEntity == null)
			{
				Fail(EAITypedRouteFailReason.EntityInvalid);
				DispatchPendingFailure();
				return;
			}
			switch (m_state)
			{
			case EExecutionState.FollowingPoints:
				UpdateFollower(aliveEntity, deltaTime);
				break;
			case EExecutionState.PreparingJump:
				m_jumpPrepareElapsed += Mathf.Max(0f, deltaTime);
				if (m_jumpPrepareElapsed >= 0.25f)
				{
					BeginJump();
				}
				break;
			case EExecutionState.Jumping:
				UpdateJumpWatchdog(Mathf.Max(0f, deltaTime));
				break;
			case EExecutionState.ValidatingLanding:
				ValidateLanding();
				break;
			}
			if (m_pendingFailure)
			{
				DispatchPendingFailure();
			}
		}
	}

	public void Cancel(int requestId)
	{
		if (requestId != 0 && requestId == m_currentRequestId)
		{
			CancelCurrent();
		}
	}

	public void CancelCurrent()
	{
		if (m_currentRequestId != 0 || IsRunning || m_pendingFailure)
		{
			GetAliveEntity();
			InvalidateAsyncOperations();
			CleanupMotion();
			m_state = EExecutionState.Canceled;
			m_currentRequestId = 0;
			m_pendingFailure = false;
			m_onArrived = null;
			m_onFailed = null;
		}
	}

	private int NextRequestId()
	{
		m_nextRequestId++;
		if (m_nextRequestId <= 0)
		{
			m_nextRequestId = 1;
		}
		return m_nextRequestId;
	}

	private bool ValidateRoute(out EAITypedRouteFailReason reason, out int invalidIndex)
	{
		reason = EAITypedRouteFailReason.InvalidRoute;
		invalidIndex = -1;
		if (m_route.Count == 0 || m_route.get_Item(0).IncomingSegmentType != EWorldPathSegmentType.NavMesh)
		{
			return false;
		}
		for (int i = 0; i < m_route.Count; i++)
		{
			WorldPathWaypoint worldPathWaypoint = m_route.get_Item(i);
			if (!IsFinite(worldPathWaypoint.Position) || (worldPathWaypoint.IncomingSegmentType != EWorldPathSegmentType.NavMesh && worldPathWaypoint.IncomingSegmentType != EWorldPathSegmentType.Jump))
			{
				reason = EAITypedRouteFailReason.InvalidWaypoint;
				invalidIndex = i;
				return false;
			}
			if (worldPathWaypoint.IncomingSegmentType == EWorldPathSegmentType.Jump && (i == 0 || !float.IsFinite(worldPathWaypoint.JumpHeight) || worldPathWaypoint.JumpHeight <= 0f || !float.IsFinite(worldPathWaypoint.Gravity) || worldPathWaypoint.Gravity <= 0f || (worldPathWaypoint.Position - m_route.get_Item(i - 1).Position).sqrMagnitude <= Mathf.Epsilon))
			{
				reason = EAITypedRouteFailReason.InvalidWaypoint;
				invalidIndex = i;
				return false;
			}
		}
		return true;
	}

	public bool TryGetCurrentTarget(out Vector3 target)
	{
		target = default;
		AliveEntity aliveEntity = GetAliveEntity();
		if (m_state == EExecutionState.FollowingPoints && aliveEntity != null)
		{
			return m_follower.TryGetCurrentTarget(aliveEntity.transform.position, out target);
		}
		return false;
	}

	public bool TryGetMoveSpeed(out float speed)
	{
		speed = ((m_state == EExecutionState.FollowingPoints) ? m_moveSpeed : 0f);
		if (IsRunning)
		{
			return m_state != EExecutionState.Jumping;
		}
		return false;
	}

	private bool TryProjectGround(Vector3 point, out Vector3 grounded, out string reason)
	{
		grounded = point;
		reason = "NoWalkableGround";
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null || !IsFinite(point))
		{
			return false;
		}
		CharacterMovement characterMovement = aliveEntity.characterMovement;
		float num = Mathf.Max(1f, characterMovement.stepOffset + 0.5f);
		characterMovement.ComputeGroundDistance(point + Vector3.up * num, characterMovement.radius, num * 2f, num * 2f, out var outGroundResult);
		if (!outGroundResult.isWalkableGround || Vector3.Angle(Vector3.up, outGroundResult.surfaceNormal) > characterMovement.slopeLimit)
		{
			return false;
		}
		grounded = outGroundResult.position;
		if (!IsFinite(grounded) || Mathf.Abs(grounded.y - point.y) > num)
		{
			reason = "GroundCorrection";
			return false;
		}
		int num2 = characterMovement.OverlapTest(grounded + Vector3.up * 0.02f, aliveEntity.transform.rotation, characterMovement.radius, characterMovement.height, characterMovement.collisionLayers, m_overlaps, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num2; i++)
		{
			Collider collider = m_overlaps[i];
			if (collider != null && !collider.transform.IsChildOf(characterMovement.transform))
			{
				reason = "BodyOverlap";
				return false;
			}
		}
		reason = null;
		return true;
	}

	private bool TryGetFallbackGraph()
	{
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(m_explicitGraphName))
		{
			return PathFinder.TryGetGraphIndex(m_explicitGraphName, out m_graphIndex);
		}
		return PathFinder.TryGetNearestGraphIndex(PathFinder.GraphType.World, aliveEntity.transform.position, out m_graphIndex, onlyXZ: false, PathFinder.ETagFlag.Ground, aliveEntity.data.characterControlProperty.MinSwimmingDepth());
	}

	private bool TryProjectLanding(Vector3 point, WorldPathWaypoint waypoint, int routeIndex, out Vector3 nearest)
	{
		if (TryProjectGround(point, out nearest, out var _))
		{
			return true;
		}
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity != null && m_landingFallbackRoutes.Add(routeIndex) && TryGetFallbackGraph() && PathFinder.FindNearestStrict(point, out nearest, m_graphIndex, onlyXZ: false, PathFinder.ETagFlag.Ground, aliveEntity.data.characterControlProperty.MinSwimmingDepth()) && IsFinite(nearest))
		{
			return IsWithinAnchorProjectionTolerance(waypoint, nearest);
		}
		return false;
	}

	private void StartFallback(int routeIndex, string reason)
	{
		m_follower.Cancel();
		if (!m_fallbackRoutes.Add(routeIndex))
		{
			Fail(EAITypedRouteFailReason.NavMeshStuck, routeIndex, reason);
			return;
		}
		m_fallbackReason = reason;
		m_pathGeneration++;
		if (m_segmentIndex < m_segments.Count)
		{
			m_segments.RemoveRange(m_segmentIndex, m_segments.Count - m_segmentIndex);
		}
		m_buildRouteIndex = routeIndex;
		m_state = EExecutionState.BuildingPath;
		if (!TryGetFallbackGraph())
		{
			Fail(EAITypedRouteFailReason.NavMeshPathNotFound, routeIndex, reason);
			return;
		}
		AliveEntity aliveEntity = GetAliveEntity();
		WorldPathWaypoint worldPathWaypoint = m_route.get_Item(routeIndex);
		if (!PathFinder.FindNearestStrict(worldPathWaypoint.Position, out var nearest, m_graphIndex, onlyXZ: false, PathFinder.ETagFlag.Ground, aliveEntity.data.characterControlProperty.MinSwimmingDepth()) || !IsFinite(nearest) || !IsWithinAnchorProjectionTolerance(worldPathWaypoint, nearest))
		{
			Fail(EAITypedRouteFailReason.NavMeshPathNotFound, routeIndex, "FallbackAnchorProjection");
			return;
		}
		worldPathWaypoint.Position = nearest;
		m_route.set_Item(routeIndex, worldPathWaypoint);
		RequestPathSegment(GetAliveEntity().transform.position, m_route.get_Item(routeIndex).Position, m_requestGeneration, routeIndex);
	}

	private void BuildNextRouteSegment(int generation)
	{
		if (!IsCurrentBuild(generation))
		{
			return;
		}
		if (m_buildRouteIndex >= m_route.Count)
		{
			Complete();
			return;
		}
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid, m_buildRouteIndex);
			return;
		}
		int buildRouteIndex = m_buildRouteIndex;
		WorldPathWaypoint worldPathWaypoint = m_route.get_Item(buildRouteIndex);
		if (worldPathWaypoint.IncomingSegmentType == EWorldPathSegmentType.Jump)
		{
			if (!TryProjectLanding(worldPathWaypoint.Position, worldPathWaypoint, buildRouteIndex, out var nearest))
			{
				Fail(EAITypedRouteFailReason.AnchorOutsideWorldGraph, buildRouteIndex);
				return;
			}
			worldPathWaypoint.Position = nearest;
			m_route.set_Item(buildRouteIndex, worldPathWaypoint);
			m_segments.Add(new ExecutionSegment
			{
				Type = EWorldPathSegmentType.Jump,
				RouteIndex = buildRouteIndex,
				JumpLanding = worldPathWaypoint
			});
			BeginCurrentSegment();
		}
		else
		{
			ExecutionSegment executionSegment = new ExecutionSegment
			{
				Type = EWorldPathSegmentType.NavMesh,
				RouteIndex = buildRouteIndex
			};
			if (!m_spline.Build(m_route, buildRouteIndex, aliveEntity.transform.position, m_sampleSpacing, m_curveDeviation, TryProjectGround, executionSegment.NavPoints, out var reason))
			{
				StartFallback(buildRouteIndex, reason);
				return;
			}
			worldPathWaypoint.Position = executionSegment.NavPoints.get_Item(executionSegment.NavPoints.Count - 1);
			m_route.set_Item(buildRouteIndex, worldPathWaypoint);
			m_segments.Add(executionSegment);
			BeginCurrentSegment();
		}
	}

	private void RequestPathSegment(Vector3 start, Vector3 end, int generation, int routeIndex)
	{
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid, routeIndex);
			return;
		}
		float radius = Math.Min(aliveEntity.characterMovement.radius, 3f);
		float wadeDepth = aliveEntity.data.characterControlProperty.MinSwimmingDepth();
		int graphIndex = m_graphIndex;
		int pathGeneration = ++m_pathGeneration;
		PathFinder.SearchPathForAITypedRoute(start, end, (List<Vector3> path) =>
		{
			if (pathGeneration == m_pathGeneration)
			{
				OnPathFound(path, generation, routeIndex, start);
			}
		}, (Path path) =>
		{
			if (pathGeneration == m_pathGeneration)
			{
				OnPathFailed(generation, routeIndex, PathFinder.GetPathFailureDiagnostics(path, graphIndex, start, end, radius, wadeDepth, PathFinder.ETagFlag.Ground));
			}
		}, graphIndex, radius, wadeDepth, PathFinder.ETagFlag.Ground, optimizedPath: false, calculatePartial: false);
	}

	private void OnPathFound(List<Vector3> path, int generation, int routeIndex, Vector3 startPosition)
	{
		if (!IsCurrentBuild(generation) || routeIndex != m_buildRouteIndex)
		{
			return;
		}
		if (GetAliveEntity() == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid, routeIndex);
			return;
		}
		if (path == null || path.Count == 0)
		{
			Fail(EAITypedRouteFailReason.NavMeshPathNotFound, routeIndex);
			return;
		}
		ExecutionSegment executionSegment = new ExecutionSegment
		{
			Type = EWorldPathSegmentType.NavMesh,
			RouteIndex = routeIndex
		};
		for (int i = 0; i < path.Count; i++)
		{
			if (!IsFinite(path.get_Item(i)))
			{
				Fail(EAITypedRouteFailReason.NavMeshPathNotFound, routeIndex);
				return;
			}
			executionSegment.NavPoints.Add(path.get_Item(i));
		}
		bool flag = false;
		if (m_ignoreY && executionSegment.NavPoints.Count > 1 && ShouldRemoveInitialProjectedPoint(executionSegment.NavPoints, startPosition))
		{
			executionSegment.NavPoints.RemoveAt(0);
			flag = true;
		}
		Vector3 position = m_route.get_Item(routeIndex).Position;
		bool flag2 = false;
		if ((executionSegment.NavPoints.get_Item(executionSegment.NavPoints.Count - 1) - position).sqrMagnitude <= 0.0001f)
		{
			executionSegment.NavPoints.set_Item(executionSegment.NavPoints.Count - 1, position);
		}
		else if (m_ignoreY && ShouldReplaceTerminalPointWithAnchor(executionSegment.NavPoints, position))
		{
			executionSegment.NavPoints.set_Item(executionSegment.NavPoints.Count - 1, position);
			flag2 = true;
		}
		else
		{
			executionSegment.NavPoints.Add(position);
		}
		_ = flag | flag2;
		m_segments.Add(executionSegment);
		BeginCurrentSegment();
	}

	private void OnPathFailed(int generation, int routeIndex, string details)
	{
		if (IsCurrentBuild(generation) && routeIndex == m_buildRouteIndex)
		{
			Fail(EAITypedRouteFailReason.NavMeshPathNotFound, routeIndex, details);
		}
	}

	private bool IsCurrentBuild(int generation)
	{
		if (generation == m_requestGeneration && m_currentRequestId != 0)
		{
			return m_state == EExecutionState.BuildingPath;
		}
		return false;
	}

	private void BeginCurrentSegment()
	{
		if (m_segmentIndex >= m_segments.Count)
		{
			Complete();
			return;
		}
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid);
			return;
		}
		ExecutionSegment executionSegment = m_segments.get_Item(m_segmentIndex);
		if (executionSegment.Type == EWorldPathSegmentType.Jump)
		{
			BeginJumpPreparation();
			return;
		}
		m_state = EExecutionState.FollowingPoints;
		aliveEntity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		int num = executionSegment.RouteIndex + 1;
		float reachDistance = ((num < m_route.Count && m_route.get_Item(num).IncomingSegmentType == EWorldPathSegmentType.Jump) ? 2.5f : 0.3f);
		m_follower.StartPath(executionSegment.NavPoints, aliveEntity.transform.position, reachDistance, m_ignoreY);
	}

	private void UpdateFollower(AliveEntity entity, float deltaTime)
	{
		AITypedRoutePointFollower.Result result = m_follower.Update(entity.transform.position, deltaTime);
		if (result != AITypedRoutePointFollower.Result.Following)
		{
			int routeIndex = CurrentSegment.RouteIndex;
			if (result == AITypedRoutePointFollower.Result.Stuck)
			{
				StartFallback(routeIndex, "RuntimeStuck");
				return;
			}
			m_follower.Cancel();
			m_segmentIndex++;
			m_buildRouteIndex = routeIndex + 1;
			m_state = EExecutionState.BuildingPath;
			BuildNextRouteSegment(m_requestGeneration);
		}
	}

	private bool IsWithinAnchorProjectionTolerance(WorldPathWaypoint waypoint, Vector3 nearest)
	{
		Vector3 value = waypoint.Position - nearest;
		if (m_ignoreY)
		{
			return HorizontalSqrMagnitude(value) <= 100f;
		}
		return value.sqrMagnitude <= 100f;
	}

	private void BeginJumpPreparation()
	{
		AliveEntity aliveEntity = GetAliveEntity();
		ExecutionSegment currentSegment = CurrentSegment;
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid);
			return;
		}
		if (currentSegment == null || currentSegment.RouteIndex <= 0 || currentSegment.RouteIndex >= m_route.Count)
		{
			Fail(EAITypedRouteFailReason.InvalidWaypoint);
			return;
		}
		m_pathGeneration++;
		m_follower.Cancel();
		aliveEntity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		if (!IsWithinJumpLaunchTolerance(aliveEntity.transform.position, m_route.get_Item(currentSegment.RouteIndex - 1).Position))
		{
			Fail(EAITypedRouteFailReason.JumpLaunchMissed, currentSegment.RouteIndex);
			return;
		}
		ClearMoveVelocity(aliveEntity);
		m_jumpPrepareElapsed = 0f;
		m_state = EExecutionState.PreparingJump;
	}

	private void BeginJump()
	{
		AliveEntity aliveEntity = GetAliveEntity();
		ExecutionSegment segment = CurrentSegment;
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid);
			return;
		}
		if (segment == null || segment.Type != EWorldPathSegmentType.Jump || segment.RouteIndex <= 0)
		{
			Fail(EAITypedRouteFailReason.InvalidWaypoint);
			return;
		}
		Vector3 position = m_route.get_Item(segment.RouteIndex - 1).Position;
		if (!IsWithinJumpLaunchTolerance(aliveEntity.transform.position, position))
		{
			Fail(EAITypedRouteFailReason.JumpLaunchMissed, segment.RouteIndex);
			return;
		}
		if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.GuideJump)
		{
			Fail(EAITypedRouteFailReason.JumpInterrupted, segment.RouteIndex);
			return;
		}
		if (!TryCalculateJumpDuration(aliveEntity.transform.position, segment.JumpLanding.Position, segment.JumpLanding.JumpHeight, segment.JumpLanding.Gravity, out var duration))
		{
			Fail(EAITypedRouteFailReason.JumpInvalidArguments, segment.RouteIndex);
			return;
		}
		int requestGeneration = m_requestGeneration;
		int jumpGeneration = ++m_jumpGeneration;
		m_state = EExecutionState.Jumping;
		m_ownsGuideJumpState = true;
		m_jumpElapsed = 0f;
		m_jumpTimeout = duration + 0.5f;
		ClearMoveVelocity(aliveEntity);
		GuideJumpStateArgs guideJumpStateArgs = ClassManager.Get<GuideJumpStateArgs>();
		guideJumpStateArgs.startPos = aliveEntity.transform.position;
		guideJumpStateArgs.endPos = segment.JumpLanding.Position;
		guideJumpStateArgs.landHeight = segment.JumpLanding.JumpHeight;
		guideJumpStateArgs.gravity = segment.JumpLanding.Gravity;
		guideJumpStateArgs.callback = null;
		guideJumpStateArgs.resultCallback = (EGuideJumpExitReason reason) =>
		{
			OnGuideJumpExited(reason, requestGeneration, jumpGeneration, segment.RouteIndex);
		};
		aliveEntity.state.globalData.SetGuideJumpStateArgs(guideJumpStateArgs);
		ClassManager.Free(guideJumpStateArgs);
		if (!aliveEntity.state.ForceChangeState(EFsmStateType.GuideJump) || aliveEntity.state.GetCurrentStateType() != EFsmStateType.GuideJump)
		{
			m_ownsGuideJumpState = false;
			Fail(EAITypedRouteFailReason.JumpInterrupted, segment.RouteIndex);
		}
	}

	private void OnGuideJumpExited(EGuideJumpExitReason reason, int requestGeneration, int jumpGeneration, int routeIndex)
	{
		if (requestGeneration == m_requestGeneration && jumpGeneration == m_jumpGeneration && m_state == EExecutionState.Jumping)
		{
			m_ownsGuideJumpState = false;
			switch (reason)
			{
			case EGuideJumpExitReason.Completed:
				m_state = EExecutionState.ValidatingLanding;
				break;
			case EGuideJumpExitReason.InvalidArguments:
				Fail(EAITypedRouteFailReason.JumpInvalidArguments, routeIndex);
				break;
			default:
				Fail(EAITypedRouteFailReason.JumpInterrupted, routeIndex);
				break;
			}
		}
	}

	private void UpdateJumpWatchdog(float deltaTime)
	{
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid);
			return;
		}
		if (aliveEntity.state.GetCurrentStateType() != EFsmStateType.GuideJump)
		{
			Fail(EAITypedRouteFailReason.JumpInterrupted, CurrentSegment?.RouteIndex ?? (-1));
			return;
		}
		m_jumpElapsed += deltaTime;
		if (m_jumpElapsed > m_jumpTimeout)
		{
			Fail(EAITypedRouteFailReason.JumpInterrupted, CurrentSegment?.RouteIndex ?? (-1));
		}
	}

	private void ValidateLanding()
	{
		AliveEntity aliveEntity = GetAliveEntity();
		ExecutionSegment currentSegment = CurrentSegment;
		if (aliveEntity == null)
		{
			Fail(EAITypedRouteFailReason.EntityInvalid);
			return;
		}
		if (currentSegment == null || currentSegment.Type != EWorldPathSegmentType.Jump)
		{
			Fail(EAITypedRouteFailReason.InvalidWaypoint);
			return;
		}
		Vector3 position = aliveEntity.transform.position;
		Vector3 position2 = currentSegment.JumpLanding.Position;
		Vector3 value = position - position2;
		if (HorizontalSqrMagnitude(value) > 9f || Mathf.Abs(value.y) > 3f)
		{
			Fail(EAITypedRouteFailReason.LandingPositionMismatch, currentSegment.RouteIndex);
			return;
		}
		if (!TryProjectLanding(position2, currentSegment.JumpLanding, currentSegment.RouteIndex, out var nearest))
		{
			Fail(EAITypedRouteFailReason.LandingOutsideWorldGraph, currentSegment.RouteIndex);
			return;
		}
		if (Vector3.Distance(position, nearest) > 3f)
		{
			Fail(EAITypedRouteFailReason.LandingPositionMismatch, currentSegment.RouteIndex);
			return;
		}
		aliveEntity.SetPosition(nearest, forceMovement: true);
		int routeIndex = currentSegment.RouteIndex;
		m_segmentIndex++;
		m_buildRouteIndex = routeIndex + 1;
		m_state = EExecutionState.BuildingPath;
		BuildNextRouteSegment(m_requestGeneration);
	}

	private void Complete()
	{
		if (m_state != EExecutionState.Completed && m_state != EExecutionState.Failed && m_state != EExecutionState.Canceled)
		{
			InvalidateAsyncOperations();
			CleanupMotion();
			m_state = EExecutionState.Completed;
			m_currentRequestId = 0;
			Action onArrived = m_onArrived;
			m_onArrived = null;
			m_onFailed = null;
			onArrived?.Invoke();
		}
	}

	private void Fail(EAITypedRouteFailReason reason, int routeIndex = -1, string details = null)
	{
		if (m_state != EExecutionState.Failed && m_state != EExecutionState.Completed && m_state != EExecutionState.Canceled)
		{
			m_pendingFailReason = reason;
			LogFailure(reason, routeIndex, details);
			InvalidateAsyncOperations();
			CleanupMotion();
			m_state = EExecutionState.Failed;
			m_pendingFailure = true;
		}
	}

	private void DispatchPendingFailure()
	{
		if (m_pendingFailure)
		{
			m_pendingFailure = false;
			m_currentRequestId = 0;
			Action<EAITypedRouteFailReason> onFailed = m_onFailed;
			EAITypedRouteFailReason pendingFailReason = m_pendingFailReason;
			m_onArrived = null;
			m_onFailed = null;
			onFailed?.Invoke(pendingFailReason);
		}
	}

	private void InvalidateAsyncOperations()
	{
		m_requestGeneration++;
		m_pathGeneration++;
		m_jumpGeneration++;
	}

	private void CleanupMotion()
	{
		m_follower.Cancel();
		AliveEntity aliveEntity = GetAliveEntity();
		if (aliveEntity != null)
		{
			bool num = m_ownsGuideJumpState && aliveEntity.state.GetCurrentStateType() == EFsmStateType.GuideJump;
			m_ownsGuideJumpState = false;
			if (num)
			{
				aliveEntity.state.ForceChangeState(EFsmStateType.Idle);
			}
			ClearMoveVelocity(aliveEntity);
			if (m_restoreMoveSettings)
			{
				aliveEntity.data.characterControlProperty.maxWalkSpeed = m_previousMaxWalkSpeed;
				aliveEntity.data.onWalk = m_previousOnWalk;
				aliveEntity.data.animator.SetBool(AnimParamHash.Walk, m_previousAnimatorWalk);
			}
			if (m_restoreMovementDirection)
			{
				aliveEntity.data.controlProperty.SetMovementDirectionType(m_previousMovementDirectionType);
			}
		}
		else
		{
			m_ownsGuideJumpState = false;
		}
		m_restoreMovementDirection = false;
		m_restoreMoveSettings = false;
	}

	private void ApplyMoveSettings(AliveEntity aliveEntity, EWorldMoveSpeedType moveSpeedType, float customSpeed)
	{
		m_previousMaxWalkSpeed = aliveEntity.data.characterControlProperty.maxWalkSpeed;
		m_previousOnWalk = aliveEntity.data.onWalk;
		m_previousAnimatorWalk = aliveEntity.data.animator.GetBool(AnimParamHash.Walk);
		m_restoreMoveSettings = true;
		float maxWalkSpeed = (m_moveSpeed = ResolveMoveSpeed(aliveEntity, moveSpeedType, customSpeed));
		bool flag = moveSpeedType == EWorldMoveSpeedType.Walk;
		aliveEntity.data.characterControlProperty.maxWalkSpeed = maxWalkSpeed;
		aliveEntity.data.onWalk = flag;
		aliveEntity.data.animator.SetBool(AnimParamHash.Walk, flag);
	}

	private static float ResolveMoveSpeed(AliveEntity aliveEntity, EWorldMoveSpeedType moveSpeedType, float customSpeed)
	{
		if (moveSpeedType == EWorldMoveSpeedType.Custom)
		{
			if (!float.IsFinite(customSpeed) || !(customSpeed > 0f))
			{
				return 5f;
			}
			return customSpeed;
		}
		float x = aliveEntity.data.GetModelScale().x;
		float speedReviseRatio = aliveEntity.data.aliveProperty.SpeedReviseRatio;
		float runBattleSpeed = aliveEntity.data.aliveProperty.runBattleSpeed;
		float stateRootMotionSpeed;
		if (runBattleSpeed == -1f)
		{
			stateRootMotionSpeed = aliveEntity.GetStateRootMotionSpeed("Run_World", x);
			stateRootMotionSpeed = aliveEntity.GetTheoreticalSpeedNoScale(stateRootMotionSpeed, speedReviseRatio);
		}
		else
		{
			stateRootMotionSpeed = aliveEntity.GetTheoreticalSpeed(runBattleSpeed, speedReviseRatio, x);
		}
		if (!float.IsFinite(stateRootMotionSpeed) || stateRootMotionSpeed <= 0f)
		{
			stateRootMotionSpeed = 5f;
		}
		if (moveSpeedType != EWorldMoveSpeedType.Walk)
		{
			return stateRootMotionSpeed;
		}
		AnimatorBlendStateInfo animatorBlendStateInfo = aliveEntity.data.animator.GetAnimatorBlendStateInfo(0, "Run_World");
		if (animatorBlendStateInfo.blendChildInfos != null && animatorBlendStateInfo.blendChildInfos.Length > 1)
		{
			float threshold = animatorBlendStateInfo.blendChildInfos[1].threshold;
			if (float.IsFinite(threshold) && threshold > 0f)
			{
				return stateRootMotionSpeed * threshold;
			}
		}
		return stateRootMotionSpeed * 0.2f;
	}

	private void LogFailure(EAITypedRouteFailReason reason, int routeIndex, string details)
	{
		AliveEntity aliveEntity = GetAliveEntity();
		int entityId = aliveEntity?.data.entityId ?? 0;
		Vector3 start = aliveEntity?.transform.position ?? Vector3.zero;
		int num = ((reason == EAITypedRouteFailReason.JumpLaunchMissed) ? (routeIndex - 1) : routeIndex);
		bool flag = num >= 0 && num < m_route.Count;
		Vector3 end = (flag ? m_route.get_Item(num).Position : Vector3.zero);
		new FailureContext(entityId, m_currentRequestId, m_segmentIndex, routeIndex, num, start, end, flag, reason, details);
	}

	private AliveEntity GetAliveEntity()
	{
		if (m_entity == null || !m_entity.IsValid())
		{
			return null;
		}
		return m_entity.GetEntity<AliveEntity>();
	}

	private bool IsWithinJumpLaunchTolerance(Vector3 current, Vector3 launch)
	{
		Vector3 value = current - launch;
		if (HorizontalSqrMagnitude(value) <= 9f)
		{
			if (!m_ignoreY)
			{
				return Mathf.Abs(value.y) <= 3f;
			}
			return true;
		}
		return false;
	}

	private static bool TryCalculateJumpDuration(Vector3 start, Vector3 end, float jumpHeight, float gravity, out float duration)
	{
		duration = 0f;
		if (!IsFinite(start) || !IsFinite(end) || !float.IsFinite(jumpHeight) || !float.IsFinite(gravity) || jumpHeight <= 0f || gravity <= 0f)
		{
			return false;
		}
		float num = end.y + jumpHeight - start.y;
		float num2 = jumpHeight;
		if (start.y > end.y)
		{
			num = jumpHeight;
			num2 = start.y + jumpHeight - end.y;
		}
		if (num <= 0f || num2 <= 0f)
		{
			return false;
		}
		duration = (Mathf.Sqrt(num) + Mathf.Sqrt(num2)) * Mathf.Sqrt(2f / gravity);
		if (float.IsFinite(duration))
		{
			return duration > Mathf.Epsilon;
		}
		return false;
	}

	private static void ClearMoveVelocity(AliveEntity aliveEntity)
	{
		aliveEntity.data.moveProperty.SetCurMoveSpeed(0f);
		aliveEntity.data.moveProperty.SetMoveDirection(Vector3.zero);
		aliveEntity.data.moveProperty.SetCurVelocity(Vector3.zero);
	}

	private static float HorizontalSqrMagnitude(Vector3 value)
	{
		return value.x * value.x + value.z * value.z;
	}

	private static bool ShouldReplaceTerminalPointWithAnchor(IReadOnlyList<Vector3> navPoints, Vector3 anchor)
	{
		if (navPoints == null || navPoints.Count == 0)
		{
			return false;
		}
		int num = navPoints.Count - 1;
		Vector3 vector = anchor - navPoints.get_Item(num);
		vector.y = 0f;
		if (HorizontalSqrMagnitude(vector) > 0.25f)
		{
			return false;
		}
		if (navPoints.Count == 1 || vector.sqrMagnitude <= Mathf.Epsilon)
		{
			return true;
		}
		Vector3 lhs = navPoints.get_Item(num) - navPoints.get_Item(num - 1);
		lhs.y = 0f;
		if (!(lhs.sqrMagnitude <= Mathf.Epsilon))
		{
			return Vector3.Dot(lhs, vector) <= 0f;
		}
		return true;
	}

	private static bool ShouldRemoveInitialProjectedPoint(IReadOnlyList<Vector3> navPoints, Vector3 startPosition)
	{
		if (navPoints == null || navPoints.Count <= 1)
		{
			return false;
		}
		Vector3 vector = navPoints.get_Item(0) - startPosition;
		vector.y = 0f;
		float num = HorizontalSqrMagnitude(vector);
		if (num <= 0.09f)
		{
			return true;
		}
		if (num > 4f)
		{
			return false;
		}
		Vector3 rhs = navPoints.get_Item(1) - navPoints.get_Item(0);
		rhs.y = 0f;
		if (rhs.sqrMagnitude > Mathf.Epsilon)
		{
			return Vector3.Dot(vector, rhs) <= 0f;
		}
		return false;
	}

	private static bool IsFinite(Vector3 value)
	{
		if (float.IsFinite(value.x) && float.IsFinite(value.y))
		{
			return float.IsFinite(value.z);
		}
		return false;
	}
}
