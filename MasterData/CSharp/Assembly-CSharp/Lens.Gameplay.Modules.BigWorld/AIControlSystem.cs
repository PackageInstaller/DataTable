using System;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AIControlSystem : ISystem, IClass, IUpdate, ITransmit, IDeading
{
	private Action m_arriveCallback;

	private float CurrentTime;

	private Transform target;

	public NavMeshAgent navmeshAgent;

	private AITypedRouteExecutor m_typedRouteExecutor;

	private EntityHandle m_aliveEntity;

	public float UpdateAI = 0.2f;

	protected Vector3 TargetLastPosition;

	protected float currentStoppingDistance = 0.1f;

	public Vector3 destination;

	public bool StartEaseIntoFinalPosition;

	private Vector3 m_lastPosition;

	[SerializeField]
	private float slowingLimit = 0.3f;

	private bool isArrived;

	private int m_weaponIndex;

	private int m_stoneId;

	private ECollectType m_collectType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticLateUpdateCondition { get; } = true;

	public bool IsTypedRouteActive => m_typedRouteExecutor?.IsRunning ?? false;

	public Vector3 NullVector { get; set; }

	public bool TargetIsMoving { get; internal set; }

	public virtual Transform Target
	{
		get
		{
			return target;
		}
		set
		{
			target = value;
		}
	}

	public virtual bool UpdateDestinationPosition { get; set; }

	public virtual Vector3 DestinationPosition { get; set; }

	public Vector3 AIDirection { get; set; }

	public bool HasArrived { get; set; }

	public virtual float CurrentStoppingDistance
	{
		get
		{
			return currentStoppingDistance;
		}
		set
		{
			currentStoppingDistance = value;
		}
	}

	public virtual float CurrentSlowingDistance { get; set; }

	public virtual float RemainingDistance { get; set; }

	public float SlowMultiplier
	{
		get
		{
			float result = 1f;
			if (CurrentSlowingDistance > CurrentStoppingDistance && RemainingDistance < CurrentSlowingDistance)
			{
				result = Mathf.Max(RemainingDistance / CurrentSlowingDistance, slowingLimit);
			}
			return result;
		}
	}

	public string className { get; set; } = "AIControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool TryGetTypedRouteTarget(out Vector3 target)
	{
		target = default;
		if (m_typedRouteExecutor != null)
		{
			return m_typedRouteExecutor.TryGetCurrentTarget(out target);
		}
		return false;
	}

	public bool TryGetTypedRouteMoveSpeed(out float speed)
	{
		speed = 0f;
		if (m_typedRouteExecutor != null)
		{
			return m_typedRouteExecutor.TryGetMoveSpeed(out speed);
		}
		return false;
	}

	public virtual bool PathPending()
	{
		if (navmeshAgent != null)
		{
			return navmeshAgent.InPathing;
		}
		return false;
	}

	protected virtual void SetRemainingDistance(float current)
	{
		RemainingDistance = current;
	}

	public bool ElapsedTime(float StartTime, float intervalTime)
	{
		return TimeManager.globalTime - StartTime >= intervalTime;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_aliveEntity = entity;
		NullVector = new Vector3(-998.9999f, -998.9999f, -998.9999f);
		navmeshAgent = new NavMeshAgent();
		navmeshAgent.Init(m_aliveEntity);
		m_typedRouteExecutor = new AITypedRouteExecutor();
		m_typedRouteExecutor.Init(m_aliveEntity);
		m_aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.navmeshAgent = navmeshAgent;
	}

	private void OnArrived()
	{
		navmeshAgent.enable = false;
		isArrived = true;
		StartEaseIntoFinalPosition = false;
		m_arriveCallback?.Invoke();
		m_arriveCallback = null;
		m_aliveEntity.GetEntity<HeroEntity>()?.data?.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
	}

	private void OnStartMove()
	{
		m_aliveEntity.GetEntity<AliveEntity>().state.SetPose(EFsmPoseType.AIControlMove);
		m_aliveEntity.GetEntity<HeroEntity>()?.data?.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		StartEaseIntoFinalPosition = false;
		WalkMoveUtility.TrySetupMainControlRunState(m_aliveEntity);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
		navmeshAgent.OnUpdate();
		m_typedRouteExecutor?.OnLateUpdate(Time.deltaTime);
		if (StartEaseIntoFinalPosition)
		{
			if (isArrived)
			{
				if (m_aliveEntity.GetEntity<AliveEntity>().state.GetPose() == EFsmPoseType.AIControlMove)
				{
					float x = Mathf.Lerp(m_aliveEntity.GetEntity<AliveEntity>().transform.position.x, destination.x, 1f - Mathf.Exp(-5f * Time.deltaTime));
					float y = Mathf.Lerp(m_aliveEntity.GetEntity<AliveEntity>().transform.position.y, destination.y, 1f - Mathf.Exp(-5f * Time.deltaTime));
					float z = Mathf.Lerp(m_aliveEntity.GetEntity<AliveEntity>().transform.position.z, destination.z, 1f - Mathf.Exp(-5f * Time.deltaTime));
					m_aliveEntity.GetEntity<AliveEntity>().SetPosition(new Vector3(x, y, z));
				}
				else
				{
					StartEaseIntoFinalPosition = false;
					isArrived = false;
				}
			}
			else if (Vector3.Distance(m_lastPosition, destination) < Vector3.Distance(m_lastPosition, m_aliveEntity.GetEntity<AliveEntity>().transform.position))
			{
				isArrived = true;
				StartEaseIntoFinalPosition = false;
			}
		}
		m_lastPosition = m_aliveEntity.GetEntity<AliveEntity>().transform.position;
	}

	private bool IsPointInFront(Vector3 objectPosition, Vector3 objectDirection, Vector3 pointPosition)
	{
		return Vector3.Dot(pointPosition - objectPosition, objectDirection) > 0f;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SetAITypedRoute:
			if (args is SetAITypedRouteArgs setAITypedRouteArgs)
			{
				navmeshAgent.StopPathing(isInvoke: false);
				navmeshAgent.enable = false;
				m_arriveCallback = null;
				StartEaseIntoFinalPosition = false;
				isArrived = false;
				m_aliveEntity.GetEntity<AliveEntity>().state.SetPose(EFsmPoseType.AIControlMove);
				setAITypedRouteArgs.AcceptedRequestId = m_typedRouteExecutor?.Start(setAITypedRouteArgs.Route, setAITypedRouteArgs.ArriveCallback, setAITypedRouteArgs.FailCallback, setAITypedRouteArgs.IgnoreY, setAITypedRouteArgs.MoveSpeedType, setAITypedRouteArgs.MoveSpeed, setAITypedRouteArgs.GraphName, setAITypedRouteArgs.PathSampleSpacing, setAITypedRouteArgs.MaxCurveDeviation) ?? 0;
			}
			break;
		case ETransmitType.CancelAITypedRoute:
			if (args is CancelAITypedRouteArgs cancelAITypedRouteArgs)
			{
				m_typedRouteExecutor?.Cancel(cancelAITypedRouteArgs.RequestId);
			}
			break;
		case ETransmitType.SetAIDestination:
			if (args is SetAIDestinationArgs setAIDestinationArgs)
			{
				m_typedRouteExecutor?.CancelCurrent();
				StartEaseIntoFinalPosition = false;
				isArrived = false;
				destination = setAIDestinationArgs.destination;
				m_arriveCallback = setAIDestinationArgs.arriveCallback;
				if (setAIDestinationArgs.slidingMove)
				{
					m_arriveCallback?.Invoke();
					m_arriveCallback = null;
				}
				else
				{
					navmeshAgent.SetDestinationWithNavMesh(setAIDestinationArgs.destination, OnStartMove, OnArrived, null, setAIDestinationArgs.failCallback, setAIDestinationArgs.stuckCallback);
					navmeshAgent.enable = true;
				}
			}
			break;
		case ETransmitType.SetAIDestinationAutoRunTest:
		{
			m_typedRouteExecutor?.CancelCurrent();
			StartEaseIntoFinalPosition = false;
			isArrived = false;
			SetAIDestinationAutoRunTestArgs setAIDestinationAutoRunTestArgs = args as SetAIDestinationAutoRunTestArgs;
			destination = setAIDestinationAutoRunTestArgs.destination;
			m_arriveCallback = setAIDestinationAutoRunTestArgs.arriveCallback;
			if (setAIDestinationAutoRunTestArgs.slidingMove)
			{
				m_arriveCallback?.Invoke();
				m_arriveCallback = null;
			}
			else
			{
				m_aliveEntity.GetEntity<AliveEntity>().state.SetPose(EFsmPoseType.AIControlMove);
				navmeshAgent.SetDestinationWithNavMeshAutoRun(setAIDestinationAutoRunTestArgs.waypoints, OnStartMove, OnArrived);
				navmeshAgent.enable = true;
			}
			break;
		}
		case ETransmitType.TransferStart:
			m_typedRouteExecutor?.CancelCurrent();
			StartEaseIntoFinalPosition = false;
			if (navmeshAgent.InPathing)
			{
				navmeshAgent.StopPathing(isInvoke: false);
				navmeshAgent.enable = false;
				isArrived = true;
				StartEaseIntoFinalPosition = false;
				m_aliveEntity.GetEntity<HeroEntity>()?.data?.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
			}
			break;
		case ETransmitType.CastInput:
			m_typedRouteExecutor?.CancelCurrent();
			StartEaseIntoFinalPosition = false;
			CastInputHandler();
			break;
		}
	}

	public void OnDeading()
	{
		m_typedRouteExecutor?.CancelCurrent();
		navmeshAgent?.StopPathing(isInvoke: false);
		if (navmeshAgent != null)
		{
			navmeshAgent.enable = false;
		}
		m_arriveCallback = null;
		StartEaseIntoFinalPosition = false;
	}

	public void OnReset()
	{
		m_typedRouteExecutor?.CancelCurrent();
		navmeshAgent?.StopPathing(isInvoke: false);
		if (navmeshAgent != null)
		{
			navmeshAgent.enable = false;
		}
		m_arriveCallback = null;
		StartEaseIntoFinalPosition = false;
	}

	public virtual void UpdateAgent()
	{
		_ = HasArrived;
		if (!PathPending())
		{
			SetRemainingDistance(navmeshAgent.remainingDistance);
			if (!Arrive_Destination())
			{
				CalculatePath();
				Move();
			}
		}
	}

	public virtual bool Arrive_Destination()
	{
		if (CurrentStoppingDistance >= RemainingDistance)
		{
			if (IsPathIncomplete())
			{
				Stop();
				HasArrived = true;
				RemainingDistance = 0f;
				AIDirection = Vector3.zero;
			}
			HasArrived = true;
			RemainingDistance = 0f;
			AIDirection = Vector3.zero;
			Move();
			if (!target)
			{
				Stop();
			}
			return true;
		}
		return false;
	}

	protected virtual bool IsPathIncomplete()
	{
		return true;
	}

	public virtual void Stop()
	{
		AIDirection = Vector3.zero;
		DestinationPosition = NullVector;
	}

	public virtual void CheckMovingTarget()
	{
		if (!ElapsedTime(CurrentTime, UpdateAI))
		{
			return;
		}
		if ((bool)Target)
		{
			TargetIsMoving = (Target.position - TargetLastPosition).sqrMagnitude > 0.01f / m_aliveEntity.GetEntity<AliveEntity>().transform.localScale.y;
			TargetLastPosition = Target.position;
			if (TargetIsMoving)
			{
				Update_DestinationPosition();
			}
		}
		CurrentTime = TimeManager.globalTime;
	}

	protected virtual void Update_DestinationPosition()
	{
		if (UpdateDestinationPosition)
		{
			DestinationPosition = GetTargetPosition();
			if (Vector3.Distance(DestinationPosition, m_aliveEntity.GetEntity<AliveEntity>().transform.position) >= CurrentStoppingDistance)
			{
				HasArrived = false;
				CalculatePath();
				Move();
			}
			else
			{
				HasArrived = true;
			}
		}
	}

	public void CalculatePath()
	{
		if (navmeshAgent != null)
		{
			if (navmeshAgent.destination != DestinationPosition)
			{
				navmeshAgent.SetDestinationWithNavMesh(DestinationPosition, null, null);
			}
			if (navmeshAgent.desiredVelocity != Vector3.zero)
			{
				AIDirection = navmeshAgent.desiredVelocity.normalized;
			}
		}
	}

	public virtual Vector3 GetTargetPosition()
	{
		return target.position;
	}

	public virtual void Move()
	{
	}

	private void CastInputHandler()
	{
		if (navmeshAgent.InPathing)
		{
			navmeshAgent.StopPathing(isInvoke: false);
			navmeshAgent.enable = false;
			isArrived = true;
			StartEaseIntoFinalPosition = false;
			m_aliveEntity.GetEntity<HeroEntity>()?.data?.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
		}
	}
}
