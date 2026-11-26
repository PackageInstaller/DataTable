using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GeometricPathFramework;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Units.World;

public class GuideNavigatorUnit : WorldUnit
{
	private const float UPDATE_INTERVAL = 0.0625f;

	private const float FIND_PATH_INTERVAL = 1f;

	private const float FADE_DURATION = 1f;

	public const float FAIL_EXTRA_RADIUS = 0.5f;

	public const float INSIDE_SPAWN_DISTANCE = 3f;

	public const float PREGOAL_TELEPORT_EXTRA_RADIUS = 3f;

	public const float DEFAULT_ARRIVAL_RADIUS = 10f;

	public const float DEFAULT_MOVABLE_RADIUS = 60f;

	public const float DEFAULT_ACTIVE_RADIUS = 120f;

	public const float DEFAULT_SHOW_GOAL_RADIUS = 80f;

	public const float DEFAULT_SPAWN_PLAYER_DIST = 100f;

	public const float DEFAULT_PLAYER_ACTIVATE_DIST = 10f;

	public const float DEFAULT_PLAYER_FOLLOW_DIST = 15f;

	public const float DEFAULT_MIN_WORLD_MOVE_SPEED = 4f;

	public const float DEFAULT_MAX_EXTRA_SPEED = 6f;

	public const float DEFAULT_ACCELERATION = 0f;

	public const float DEFAULT_CIRCLING_RADIUS = 1f;

	public const float DEFAULT_CIRCLING_SPEED = 4f;

	public const float DEFAULT_GOAL_CIRCLING_RADIUS = 3f;

	public const float DEFAULT_GOAL_CIRCLING_HEIGHT = 3f;

	public const int DEFAULT_SHOW_GOAL_EVENT_ID = 617;

	public const int DEFAULT_ARRIVAL_EVENT_ID = 618;

	private int m_ShowGoalEventId = 617;

	private int m_ArrivalEventId = 618;

	private GuideNavigatorState m_State = GuideNavigatorState.InActive;

	private int m_CurFindPathId;

	private float m_CurFindPathTime = -1f;

	private int m_TimerId = -1;

	private List<BasePathSegment> m_PathSegments;

	private int m_NextPathSegmentIndex;

	private int m_EntityId = -1;

	private WorldInstanceCreationData m_InstanceCreateData;

	private bool m_InstanceRadiusReady;

	private float m_InstanceRadius;

	private bool m_InstanceWadeDepthReady;

	private float m_InstanceWadeDepth;

	private Vector3 m_BornPos;

	private Quaternion m_BornRot;

	private Vector3 m_CachedLogicPos;

	private Vector3 m_CachedLogicFwd;

	private DoMoveHandler m_MoveHandler;

	private PlayableUnit m_PlayableUnit;

	private bool m_IsStarted;

	private bool m_IsGoalShownTriggred;

	private bool m_IsTeleportArrival;

	private bool m_IsFinishReceived;

	public override string ClassName => "GuideNavigatorUnit";

	public Vector3 targetPoint { get; set; }

	public float arrivalRadius { get; set; } = 10f;

	public float movableRadius { get; set; } = 60f;

	public float activeRadius { get; set; } = 120f;

	public float showGoalRadius { get; set; } = 80f;

	public float spawnPlayerDist { get; set; } = 100f;

	public float playerActivateDist { get; set; } = 10f;

	public float playerFollowDist { get; set; } = 15f;

	public float navigatorMinWorldMoveSpeed { get; set; } = 4f;

	public float navigatorMaxExtraSpeed { get; set; } = 6f;

	public float navigatorAcceleration { get; set; }

	public float circlingRadius { get; set; } = 1f;

	public float circlingSpeed { get; set; } = 4f;

	public float goalCirclingRadius { get; set; } = 3f;

	public float goalCirclingHeight { get; set; } = 3f;

	public string circlingSound { get; set; } = "";

	public string moveSound { get; set; } = "";

	public string goalReachSound { get; set; } = "";

	public string stopSound { get; set; } = "";

	public Action OnInstanceCreateStart { get; set; }

	public Action<IWorldInstance> OnInstanceCreateFinish { get; set; }

	public Action OnInstanceDestory { get; set; }

	public PlayableUnit playableUnit
	{
		get
		{
			if (m_PlayableUnit == null)
			{
				m_PlayableUnit = GetPlayableUnit();
			}
			return m_PlayableUnit;
		}
	}

	private bool TryGetInstanceRadius(out float radius)
	{
		if (m_InstanceRadiusReady)
		{
			radius = m_InstanceRadius;
			return true;
		}
		m_InstanceRadiusReady = TryGetColliderInfo(out m_InstanceRadius, out var _);
		radius = m_InstanceRadius;
		return m_InstanceRadiusReady;
	}

	private bool TryGetInstanceWadeDepth(out float wadeDepth)
	{
		if (m_InstanceWadeDepthReady)
		{
			wadeDepth = m_InstanceWadeDepth;
			return true;
		}
		m_InstanceWadeDepthReady = TryGetWadeDepth(out m_InstanceWadeDepth);
		wadeDepth = m_InstanceWadeDepth;
		return m_InstanceWadeDepthReady;
	}

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		m_State = GuideNavigatorState.None;
		m_CurFindPathId = 0;
		m_CurFindPathTime = -1f;
		m_TimerId = -1;
		m_EntityId = -1;
		m_InstanceCreateData = m_CreateDataCache.ParseEntityCreateData();
		m_InstanceCreateData.worldUnitId = id;
		m_InstanceCreateData.callback = this;
		m_IsStarted = false;
		m_IsGoalShownTriggred = false;
		m_IsTeleportArrival = false;
		m_IsFinishReceived = false;
	}

	public void Initialize(Vector3 targetPos, float arrivalRadius = 10f, float movableRadius = 60f, float activeRadius = 120f, float showGoalRadius = 80f, float spawnPlayerDist = 100f, float playerActivateDist = 10f, float playerFollowDist = 15f, float navigatorMinSpeed = 4f, float navigatorMaxExSpeed = 6f, float navigatorAcceleration = 0f, float circlingRadius = 1f, float circlingSpeed = 4f, float goalCirclingRadius = 3f, float goalCirclingHeight = 3f, string circlingSound = "", string moveSound = "", string goalReachSound = "", string stopSound = "", int showGoalEventId = 617, int arrivalEventId = 618)
	{
		targetPoint = targetPos;
		this.arrivalRadius = arrivalRadius;
		this.movableRadius = movableRadius;
		this.activeRadius = activeRadius;
		this.showGoalRadius = showGoalRadius;
		this.spawnPlayerDist = spawnPlayerDist;
		this.playerActivateDist = playerActivateDist;
		this.playerFollowDist = playerFollowDist;
		navigatorMinWorldMoveSpeed = navigatorMinSpeed;
		navigatorMaxExtraSpeed = navigatorMaxExSpeed;
		this.navigatorAcceleration = navigatorAcceleration;
		this.circlingRadius = circlingRadius;
		this.circlingSpeed = circlingSpeed;
		this.goalCirclingRadius = goalCirclingRadius;
		this.goalCirclingHeight = goalCirclingHeight;
		this.circlingSound = circlingSound;
		this.moveSound = moveSound;
		this.goalReachSound = goalReachSound;
		this.stopSound = stopSound;
		m_ShowGoalEventId = showGoalEventId;
		m_ArrivalEventId = arrivalEventId;
		m_State = GuideNavigatorState.InActive;
		m_TimerId = TimerMgr.instance.Repeat(UpdateCb, 0.0625f);
	}

	public void OnRewardFinished()
	{
		m_IsFinishReceived = true;
	}

	private PlayableUnit GetPlayableUnit()
	{
		return GetComponent<WorldUnitInstanceComponent>()?.belongObject?.belongUnit;
	}

	private void UpdateCb(float deltaTime)
	{
		switch (m_State)
		{
		case GuideNavigatorState.InActive:
			OnUpdate_InActive();
			break;
		case GuideNavigatorState.Staying:
			OnUpdate_Staying();
			break;
		case GuideNavigatorState.Guiding:
			OnUpdate_Guiding();
			break;
		case GuideNavigatorState.PreGoalMoving:
			OnUpdate_PreGoalMoving();
			break;
		case GuideNavigatorState.AtGoal:
			OnUpdate_AtGoal();
			break;
		case GuideNavigatorState.Creating:
			break;
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		if (m_TimerId > 0)
		{
			TimerMgr.instance.Stop(m_TimerId);
		}
		if (m_PathSegments != null)
		{
			AzurCollectionPool<List<BasePathSegment>, BasePathSegment>.Release(m_PathSegments);
			m_PathSegments = null;
		}
		if (m_MoveHandler != null)
		{
			m_MoveHandler.Kill();
			m_MoveHandler = null;
		}
		m_PlayableUnit = null;
		DestroyInstance();
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		OnInstanceCreateFinish?.Invoke(worldInstance);
		if (worldInstance is AliveEntity aliveEntity)
		{
			aliveEntity.characterMovement.SetIgnoreNavMeshLimit(enable: true);
			aliveEntity.data.SetBornPos(m_BornPos);
			aliveEntity.data.SetBornRot(m_BornRot);
			aliveEntity.SetWorldPosition(m_BornPos);
			aliveEntity.SetRotation(m_BornRot);
			aliveEntity.GraduallyFade(visible: true, 1f);
		}
		AudioManager.Play("Play_Motion_Interaction_Drop");
		SwitchToState(GuideNavigatorState.Staying);
	}

	private void SwitchToState(GuideNavigatorState newState)
	{
		m_State = newState;
		switch (newState)
		{
		case GuideNavigatorState.InActive:
			OnEnterInactiveState();
			break;
		case GuideNavigatorState.Staying:
			OnEnterStayingState();
			break;
		case GuideNavigatorState.Guiding:
			OnEnterGuidingState();
			break;
		case GuideNavigatorState.PreGoalMoving:
			OnEnterPreGoalMoveState();
			break;
		case GuideNavigatorState.AtGoal:
			OnEnterAtGoalState();
			break;
		case GuideNavigatorState.Finished:
			OnEnterFinishedState();
			break;
		case GuideNavigatorState.Creating:
			break;
		}
	}

	private void OnUpdate_InActive()
	{
		if (TryGetMainPlayerPos(out var mainPlayerPos))
		{
			float sqrMagnitude = (mainPlayerPos - targetPoint).sqrMagnitude;
			if (!m_IsGoalShownTriggred)
			{
				m_IsGoalShownTriggred = CheckForShowGoal(sqrMagnitude);
			}
			CheckForActivation(sqrMagnitude);
		}
	}

	private void OnUpdate_Staying()
	{
		if (TryGetMainPlayerPos(out var mainPlayerPos))
		{
			float sqrMagnitude = (mainPlayerPos - targetPoint).sqrMagnitude;
			if (!m_IsGoalShownTriggred)
			{
				m_IsGoalShownTriggred = CheckForShowGoal(sqrMagnitude);
			}
			Vector3 logicPos = GetLogicPos();
			float sqrMagnitude2 = (logicPos - targetPoint).sqrMagnitude;
			if (!CheckForArriving(sqrMagnitude, sqrMagnitude2) && !CheckForInactive(sqrMagnitude))
			{
				float sqrMagnitude3 = (mainPlayerPos - logicPos).sqrMagnitude;
				CheckForGuilding(sqrMagnitude3);
			}
		}
	}

	private void OnUpdate_Guiding()
	{
		if (TryGetMainPlayerPos(out var mainPlayerPos))
		{
			float sqrMagnitude = (mainPlayerPos - targetPoint).sqrMagnitude;
			if (!m_IsGoalShownTriggred)
			{
				m_IsGoalShownTriggred = CheckForShowGoal(sqrMagnitude);
			}
			Vector3 logicPos = GetLogicPos();
			float sqrMagnitude2 = (logicPos - targetPoint).sqrMagnitude;
			if (!CheckForArriving(sqrMagnitude, sqrMagnitude2) && !CheckForInactive(sqrMagnitude))
			{
				float sqrMagnitude3 = (mainPlayerPos - logicPos).sqrMagnitude;
				CheckForStaying(sqrMagnitude3);
			}
		}
	}

	private void OnUpdate_PreGoalMoving()
	{
		CheckForAtGoal();
	}

	private void OnUpdate_AtGoal()
	{
		if (m_IsFinishReceived)
		{
			SwitchToState(GuideNavigatorState.Locked);
			DoWithEntityFadeOut(() =>
			{
				SwitchToState(GuideNavigatorState.Finished);
			});
		}
	}

	private void FindPath(Action<List<Vector3>> onPathFound, Action onPathNotFind)
	{
		if (m_CurFindPathId <= 0 && TryGetMainPlayerPos(out var mainPlayerPos) && TryGetInstanceRadius(out var radius) && TryGetInstanceWadeDepth(out var wadeDepth))
		{
			Vector3 vector = mainPlayerPos;
			Vector3 to = targetPoint;
			PathFinder.GraphType graphType = PathFinder.GraphType.World;
			PathFinder.ETagFlag tag = PathFinder.ETagFlag.Ground;
			m_CurFindPathTime = TimeManager.globalTime;
			m_CurFindPathId = NavMeshManager.CalculatePath(vector, to, onPathFound, onPathNotFind, radius, wadeDepth, graphType, tag, optimizedPath: false);
		}
	}

	private void OnCheckForStartPathFindSuccess(List<Vector3> path)
	{
		if (m_EntityId < 0 && TryGetEntityDesiredSpawnPoint(path, out var resultPos, out var nextPathPointIndex))
		{
			SwitchToState(GuideNavigatorState.Creating);
			List<Vector3> list = AzurCollectionPool<List<Vector3>, Vector3>.Get();
			GeometricPath.DetermineRawPathDirections(path, Vector3.forward, list);
			if (m_PathSegments == null)
			{
				m_PathSegments = AzurCollectionPool<List<BasePathSegment>, BasePathSegment>.Get();
			}
			float jointRadius = circlingRadius;
			GeometricPath.SmoothPathSegmentsGenerationHelper(path, list.get_Item(0), list.get_Item(list.Count - 1), jointRadius, m_PathSegments, resultPos, nextPathPointIndex, out m_NextPathSegmentIndex);
			Vector3 vector = list.get_Item(Mathf.Clamp(nextPathPointIndex - 1, 0, list.Count - 1));
			AzurCollectionPool<List<Vector3>, Vector3>.Release(list);
			m_BornPos = resultPos;
			m_BornRot = Quaternion.LookRotation(vector);
			m_CachedLogicPos = resultPos;
			m_CachedLogicFwd = vector;
			m_EntityId = EntityManager.CreateWorldEntity(m_InstanceCreateData, LoadPriority.Critical);
			OnInstanceCreateStart?.Invoke();
		}
		m_CurFindPathId = 0;
	}

	private void OnPathFindFail()
	{
		m_CurFindPathId = 0;
	}

	private bool CheckForActivation(float playerTargetDistSqr)
	{
		if (playerTargetDistSqr > activeRadius * activeRadius)
		{
			return false;
		}
		if (m_CurFindPathTime >= 0f && TimeManager.globalTime - m_CurFindPathTime <= 1f)
		{
			return false;
		}
		FindPath(OnCheckForStartPathFindSuccess, OnPathFindFail);
		return true;
	}

	private bool CheckForInactive(float playerTargetDistSqr)
	{
		if (playerTargetDistSqr <= activeRadius * activeRadius)
		{
			return false;
		}
		SwitchToState(GuideNavigatorState.Locked);
		DoWithEntityFadeOut(() =>
		{
			SwitchToState(GuideNavigatorState.InActive);
		});
		return true;
	}

	private void OnEnterInactiveState()
	{
		TryStopPlay();
	}

	private bool CheckForStaying(float playerNavigatorDistSqr)
	{
		if (playerNavigatorDistSqr <= playerFollowDist * playerFollowDist)
		{
			return false;
		}
		SwitchToState(GuideNavigatorState.Staying);
		return true;
	}

	private void OnEnterStayingState()
	{
		PlayEntitySoundEvt(circlingSound);
		if (TryGetEntityPosAndFwd(out var entityPos, out var entityFwd))
		{
			m_CachedLogicPos = entityPos;
			m_CachedLogicFwd = entityFwd;
		}
		SetEntityCircleMove(m_CachedLogicPos, circlingRadius, circlingSpeed);
	}

	private bool CheckForGuilding(float playerNavigatorDistSqr)
	{
		if (playerNavigatorDistSqr > playerActivateDist * playerActivateDist)
		{
			return false;
		}
		SwitchToState(GuideNavigatorState.Guiding);
		return true;
	}

	private void OnEnterGuidingState()
	{
		PlayEntitySoundEvt(moveSound);
		TryStartPlay();
		SetEntityCommonGeometricPathMove();
	}

	private bool CheckForShowGoal(float playerTargetDistSqr)
	{
		if (playerTargetDistSqr > showGoalRadius * showGoalRadius)
		{
			return false;
		}
		TriggerShowGoal();
		return true;
	}

	private bool CheckForArriving(float playerTargetDistSqr, float navigatorTargetDistSqr)
	{
		float num = arrivalRadius * arrivalRadius;
		if (navigatorTargetDistSqr <= num)
		{
			m_IsTeleportArrival = false;
			SwitchToState(GuideNavigatorState.PreGoalMoving);
			return true;
		}
		if (playerTargetDistSqr <= num)
		{
			m_IsTeleportArrival = true;
			SwitchToState(GuideNavigatorState.Locked);
			DoWithEntityFadeOut(() =>
			{
				SwitchToState(GuideNavigatorState.PreGoalMoving);
			});
			return true;
		}
		return false;
	}

	private void OnEnterPreGoalMoveState()
	{
		TriggerArrival();
		if (m_IsTeleportArrival)
		{
			TeleportEntityToPreGoal(goalCirclingRadius + 3f, goalCirclingHeight);
		}
		PlayEntitySoundEvt(moveSound);
		m_CachedLogicPos = targetPoint;
		TryGetEntityPosAndFwd(out var _, out m_CachedLogicFwd);
		SetEntityCircleMove(m_CachedLogicPos + goalCirclingHeight * Vector3.up, goalCirclingRadius, circlingSpeed);
	}

	private bool CheckForAtGoal()
	{
		if (m_MoveHandler == null)
		{
			return false;
		}
		if (!(m_MoveHandler.GetSteeringBehavior<InfiniteCirclePathMoveBehavior>() is InfiniteCirclePathMoveBehavior infiniteCirclePathMoveBehavior))
		{
			return false;
		}
		if (!infiniteCirclePathMoveBehavior.IsInCirclePart())
		{
			return false;
		}
		SwitchToState(GuideNavigatorState.AtGoal);
		return true;
	}

	private void OnEnterAtGoalState()
	{
		PlayEntitySoundEvt(goalReachSound);
		PlayEntitySoundEvt(circlingSound);
	}

	private void OnEnterFinishedState()
	{
		DestroyInstance();
	}

	private void DestroyInstance()
	{
		PlayEntitySoundEvt(stopSound);
		if (m_EntityId > 0)
		{
			ClearMove();
			EntityManager.RemoveEntityWithEntityId(m_EntityId);
			m_EntityId = -1;
			OnInstanceDestory?.Invoke();
		}
	}

	private void TeleportEntityToPreGoal(float distanceToGoal, float heightOffset)
	{
		AliveEntity entity = GetEntity();
		if (entity != null)
		{
			Vector3 logicPos = GetLogicPos();
			Vector3 vector = targetPoint - logicPos;
			vector.y = 0f;
			Vector3 vector2 = entity.transform.forward;
			if (vector.sqrMagnitude > 1E-06f)
			{
				vector2 = vector.normalized;
				entity.SetRotation(Quaternion.LookRotation(vector2));
			}
			entity.SetPosition(targetPoint + heightOffset * Vector3.up - vector2 * distanceToGoal);
			entity.GraduallyFade(visible: true, 1f);
		}
	}

	private void DoWithEntityFadeOut(Action callback = null)
	{
		AliveEntity entity = GetEntity();
		if (entity == null)
		{
			callback?.Invoke();
		}
		else
		{
			entity.GraduallyFade(visible: false, 1f, callback);
		}
	}

	private bool TryGetEntityDesiredSpawnPoint(List<Vector3> path, out Vector3 resultPos, out int nextPathPointIndex)
	{
		return GetSpawnPoint(path, movableRadius, arrivalRadius, activeRadius + 0.5f, out resultPos, out nextPathPointIndex);
	}

	private bool GetSpawnPoint(List<Vector3> path, float radius, float insideRadius, float failRadius, out Vector3 resultPos, out int nextPathPointIndex)
	{
		if (path.Count == 0)
		{
			resultPos = Vector3.zero;
			nextPathPointIndex = 0;
			return false;
		}
		Vector3 vector = path.get_Item(path.Count - 1);
		if ((vector - targetPoint).sqrMagnitude > insideRadius * insideRadius)
		{
			resultPos = Vector3.zero;
			nextPathPointIndex = 0;
			return false;
		}
		bool flag = false;
		Vector3 vector2 = vector;
		int num = path.Count - 1;
		for (int num2 = path.Count - 2; num2 >= 0; num2--)
		{
			Vector3 vector3 = path.get_Item(num2);
			float sqrMagnitude = (vector3 - targetPoint).sqrMagnitude;
			if (sqrMagnitude > failRadius * failRadius)
			{
				resultPos = Vector3.zero;
				nextPathPointIndex = 0;
				return false;
			}
			if (!flag)
			{
				if (sqrMagnitude > radius * radius)
				{
					flag = true;
					vector2 = MathHelper.GetLineSegmentSphereIntersectionInOut(vector, vector3, targetPoint, radius);
					num = num2;
				}
				vector = vector3;
			}
		}
		if (flag)
		{
			if (!TryGetMainPlayerPos(out var mainPlayerPos))
			{
				resultPos = Vector3.zero;
				nextPathPointIndex = 0;
				return false;
			}
			if ((vector2 - mainPlayerPos).sqrMagnitude > spawnPlayerDist * spawnPlayerDist)
			{
				resultPos = Vector3.zero;
				nextPathPointIndex = 0;
				return false;
			}
			resultPos = vector2;
			nextPathPointIndex = num + 1;
			return true;
		}
		return GetPosInPathByLength(path, 3f, insideRadius * 0.75f, out resultPos, out nextPathPointIndex);
	}

	private bool GetPosInPathByLength(List<Vector3> path, float length, float minRemainingDistance, out Vector3 resultPos, out int nextPathPointIndex)
	{
		if (path.Count == 0)
		{
			resultPos = Vector3.zero;
			nextPathPointIndex = 0;
			return false;
		}
		if (path.Count == 1 || length <= 0f)
		{
			resultPos = path.get_Item(0);
			nextPathPointIndex = 0;
			return true;
		}
		Vector3 vector = Vector3.zero;
		bool flag = false;
		float num = 0f;
		Vector3 a = path.get_Item(0);
		int num2 = -1;
		for (int i = 1; i < path.Count; i++)
		{
			Vector3 vector2 = path.get_Item(i);
			float num3 = num + Vector3.Distance(a, vector2);
			if (!flag && num3 >= length)
			{
				flag = true;
				vector = Vector3.LerpUnclamped(a, vector2, Mathf.InverseLerp(num, num3, length));
				num2 = i;
			}
			num = num3;
			a = vector2;
		}
		resultPos = vector;
		nextPathPointIndex = num2;
		if (num - length < minRemainingDistance && GetPosInPathByLengthReverse(path, minRemainingDistance, out var resultPos2, out var nextPathPointIndex2))
		{
			resultPos = resultPos2;
			nextPathPointIndex = nextPathPointIndex2;
		}
		return true;
	}

	private bool GetPosInPathByLengthReverse(List<Vector3> path, float length, out Vector3 resultPos, out int nextPathPointIndex)
	{
		if (path.Count == 0)
		{
			resultPos = Vector3.zero;
			nextPathPointIndex = 0;
			return false;
		}
		if (path.Count == 1 || length <= 0f)
		{
			resultPos = path.get_Item(path.Count - 1);
			nextPathPointIndex = path.Count - 1;
			return true;
		}
		float a = 0f;
		Vector3 a2 = path.get_Item(path.Count - 1);
		for (int num = path.Count - 2; num >= 0; num--)
		{
			Vector3 vector = path.get_Item(num);
			float num2 = Vector3.Distance(a2, vector);
			if (num2 >= length)
			{
				resultPos = Vector3.LerpUnclamped(a2, vector, Mathf.InverseLerp(a, num2, length));
				nextPathPointIndex = num + 1;
				return true;
			}
			a = num2;
			a2 = vector;
		}
		resultPos = path.get_Item(0);
		nextPathPointIndex = 0;
		return true;
	}

	private AliveEntity GetEntity()
	{
		return WorldInstance as AliveEntity;
	}

	private bool TryGetEntityPosAndFwd(out Vector3 entityPos, out Vector3 entityFwd)
	{
		if (WorldInstance is AliveEntity aliveEntity)
		{
			entityPos = aliveEntity.transform.position;
			entityFwd = aliveEntity.transform.forward;
			return true;
		}
		entityPos = Vector3.zero;
		entityFwd = Vector3.forward;
		return false;
	}

	private Vector3 GetLogicPos()
	{
		GuideNavigatorState state = m_State;
		if (state == GuideNavigatorState.Staying || state == GuideNavigatorState.AtGoal)
		{
			return m_CachedLogicPos;
		}
		if (TryGetEntityPosAndFwd(out var entityPos, out var _))
		{
			return entityPos;
		}
		return m_CachedLogicPos;
	}

	private AliveEntity GetMainPlayerEntity()
	{
		return EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
	}

	private bool TryGetMainPlayerPos(out Vector3 mainPlayerPos)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			mainPlayerPos = Vector3.zero;
			return false;
		}
		mainPlayerPos = controllingEntity.entity.transform.position;
		return true;
	}

	private void SetEntityCommonGeometricPathMove()
	{
		if (m_EntityId >= 0)
		{
			AliveEntity entity = GetEntity();
			if (entity != null)
			{
				ClearMove();
				m_MoveHandler = entity.DoCommmonGeometricPathMove(m_PathSegments, m_CachedLogicPos, m_CachedLogicFwd, m_NextPathSegmentIndex);
				SetupCommonGeometricPathMove(m_MoveHandler);
			}
		}
	}

	private void SetupCommonGeometricPathMove(DoMoveHandler handler)
	{
		handler.WithHandlerAutoFinish(autoFinish: false);
		handler.WithAutoFinish(autoFinish: true);
		if (handler.GetSteeringBehavior<CommonGeometricPathMoveBehavior>() is CommonGeometricPathMoveBehavior commonGeometricPathMoveBehavior)
		{
			commonGeometricPathMoveBehavior.SetWorldMoveSpeed(EWorldMoveSpeedType.Custom, navigatorMinWorldMoveSpeed);
		}
	}

	private void SetEntityCircleMove(Vector3 center, float radius, float speed)
	{
		if (m_EntityId >= 0)
		{
			AliveEntity entity = GetEntity();
			if (entity != null)
			{
				ClearMove();
				m_MoveHandler = entity.DoInfiniteCircleMove(center, radius, Vector3.up);
				SetupCircleMove(m_MoveHandler, speed);
			}
		}
	}

	private void SetupCircleMove(DoMoveHandler handler, float speed)
	{
		handler.WithHandlerAutoFinish(autoFinish: false);
		handler.WithAutoFinish(autoFinish: true);
		if (handler.GetSteeringBehavior<InfiniteCirclePathMoveBehavior>() is InfiniteCirclePathMoveBehavior infiniteCirclePathMoveBehavior)
		{
			infiniteCirclePathMoveBehavior.ForceSetCustomSpeed(speed);
		}
	}

	private void ClearMove()
	{
		if (m_MoveHandler != null)
		{
			if (m_MoveHandler.GetSteeringBehavior<CommonGeometricPathMoveBehavior>() is CommonGeometricPathMoveBehavior commonGeometricPathMoveBehavior)
			{
				m_NextPathSegmentIndex = commonGeometricPathMoveBehavior.CurrentPathProgressIndex + 1;
			}
			m_MoveHandler.Kill();
			m_MoveHandler = null;
		}
		GetEntity()?.SetAnimatorInteger(AnimParamHash.WorldAct, 0);
	}

	private void TryStartPlay()
	{
		if (!m_IsStarted)
		{
			m_IsStarted = true;
			PlayableUnit playableUnit = this.playableUnit;
			if (playableUnit != null)
			{
				AzurWorld.PlayableUnitMgr.TryStartPlayable(playableUnit);
			}
		}
	}

	private void TryStopPlay()
	{
		if (!m_IsStarted)
		{
			DestroyInstance();
			return;
		}
		m_IsStarted = false;
		PlayableUnit playableUnit = this.playableUnit;
		if (playableUnit == null)
		{
			DestroyInstance();
			return;
		}
		ClearMove();
		AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit);
	}

	private void TriggerShowGoal()
	{
		PlayableUnit playableUnit = this.playableUnit;
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.DoCustomEvent(-1, m_ShowGoalEventId, null);
		}
	}

	private void TriggerArrival()
	{
		TryStartPlay();
		PlayableUnit playableUnit = this.playableUnit;
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.DoCustomEvent(-1, m_ArrivalEventId, null);
		}
	}

	private void PlayEntitySoundEvt(string sndEvtName)
	{
		if (!string.IsNullOrWhiteSpace(sndEvtName))
		{
			GameObject gameObject = GetEntity()?.transform?.gameObject;
			if (gameObject != null)
			{
				AudioManager.Play(sndEvtName, gameObject);
			}
		}
	}
}
