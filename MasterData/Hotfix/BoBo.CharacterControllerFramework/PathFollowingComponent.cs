using System.Collections;
using BoBo.CharacterControllerFramework.Internal;
using EPathFollowingResult;
using EPathFollowingStatus;
using FAISystem;
using FPathFollowingResultFlags;
using UnityEngine;
using UnityEngine.AI;

public class PathFollowingComponent : MonoBehaviour
{
	public delegate void OnMoveCompleteDelegate(FPathFollowingResult Result);

	public OnMoveCompleteDelegate OnRequestFinished;

	[SerializeField]
	public EPathFollowingStatus.Type Status;

	protected bool bReachTestIncludesAgentRadius;

	protected bool bReachTestIncludesGoalRadius;

	protected bool bMoveToGoalOnLastSegment;

	protected NavMeshPath Path;

	protected NavMovementComponent MovementComp;

	protected bool bIsDecelerating;

	protected Vector3 CurrentMoveInput = Vector3.zero;

	protected int MoveSegmentStartIndex;

	protected int MoveSegmentEndIndex = 1;

	protected int DecelerationSegmentIndex = -1;

	protected float CachedBrakingDistance = 1f;

	protected Vector3 CurrentDestination;

	protected Vector3 OriginalMoveRequestGoalLocation;

	protected float AcceptanceRadius;

	protected float CurrentAcceptanceRadius;

	protected Vector3 MoveSegmentDirection;

	protected bool bWalkingNavLinkStart;

	protected float MyDefaultAcceptanceRadius;

	protected GameObject DestinationActor;

	protected float CachedBrakingMaxSpeed;

	protected bool bStopMovementOnFinish = true;

	protected float WaitingTimeout = 1f;

	protected float MinAgentRadiusPct = 1.1f;

	protected float MinAgentHalfHeightPct = 1.05f;

	protected int PreciseAcceptanceRadiusCheckStartNodeIndex;

	public static readonly float DefaultAcceptanceRadius = -1f;

	private Coroutine coroutine_OnWaitingPathTimeout;

	private bool IsDecelerating()
	{
		return bIsDecelerating;
	}

	private void Start()
	{
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		if (Status == EPathFollowingStatus.Type.Moving)
		{
			UpdatePathSegment();
		}
		if (Status == EPathFollowingStatus.Type.Moving)
		{
			FollowPathSegment(deltaTime);
		}
	}

	protected virtual void UpdatePathSegment()
	{
		if (Path == null || MovementComp == null)
		{
			return;
		}
		Vector3 actorFeetLocation = MovementComp.GetActorFeetLocation();
		if (HasMovementAuthority() && Status == EPathFollowingStatus.Type.Moving)
		{
			int num = Path.corners.Length - 1;
			bool flag = MoveSegmentEndIndex >= num;
			bool flag2 = true;
			if (MoveSegmentEndIndex > PreciseAcceptanceRadiusCheckStartNodeIndex && HasReachedDestination(actorFeetLocation))
			{
				OnSegmentFinished();
				OnPathFinished(EPathFollowingResult.Type.Success, FPathFollowingResultFlags.Type.None);
			}
			else if (!((flag && bMoveToGoalOnLastSegment) & flag2) && HasReachedCurrentTarget(actorFeetLocation))
			{
				OnSegmentFinished();
				SetNextMoveSegment();
			}
		}
	}

	protected virtual bool HasReachedDestination(Vector3 CurrentLocation)
	{
		Vector3 goalLocation = Path.corners[Path.corners.Length - 1];
		float num = 0f;
		float goalHalfHeight = 0f;
		float finalAcceptanceRadius = GetFinalAcceptanceRadius();
		return HasReachedInternal(goalLocation, bReachTestIncludesGoalRadius ? num : 0f, goalHalfHeight, CurrentLocation, finalAcceptanceRadius, bReachTestIncludesAgentRadius ? MinAgentRadiusPct : 0f);
	}

	protected virtual bool HasReachedCurrentTarget(Vector3 CurrentLocation)
	{
		if (MovementComp == null)
		{
			return false;
		}
		Vector3 currentTargetLocation = GetCurrentTargetLocation();
		Vector3 currentDirection = GetCurrentDirection();
		if (Vector3.Dot(currentTargetLocation - MovementComp.GetActorFeetLocation(), currentDirection) < 0f)
		{
			return true;
		}
		return HasReachedInternal(currentTargetLocation, 0f, 0f, CurrentLocation, CurrentAcceptanceRadius, 0.05f);
	}

	protected bool HasReachedInternal(Vector3 GoalLocation, float GoalRadius, float GoalHalfHeight, Vector3 AgentLocation, float RadiusThreshold, float AgentRadiusMultiplier)
	{
		if (MovementComp == null)
		{
			return false;
		}
		float CollisionRadius = 0f;
		float CollisionHalfHeight = 0f;
		MovementComp.gameObject.GetComponent<Pawn>().GetSimpleCollisionCylinder(ref CollisionRadius, ref CollisionHalfHeight);
		Vector3 vector = GoalLocation - AgentLocation;
		float sqrMagnitude = vector.sqrMagnitude;
		float num = RadiusThreshold + GoalRadius + CollisionRadius * AgentRadiusMultiplier;
		if (sqrMagnitude > num * num)
		{
			return false;
		}
		float num2 = Mathf.Abs(vector.y);
		float num3 = GoalHalfHeight + CollisionHalfHeight * MinAgentHalfHeightPct;
		if (num2 > num3)
		{
			return false;
		}
		return true;
	}

	protected Vector3 GetCurrentDirection()
	{
		Vector3 vector = Path.corners[MoveSegmentStartIndex];
		return (CurrentDestination - vector).normalized;
	}

	private bool HasMovementAuthority()
	{
		if (!(MovementComp == null))
		{
			return MovementComp.CanStopPathFollowing();
		}
		return true;
	}

	protected virtual void FollowPathSegment(float deltaTime)
	{
		if (Path == null || MovementComp == null)
		{
			return;
		}
		Vector3 actorFeetLocation = MovementComp.GetActorFeetLocation();
		Vector3 currentTargetLocation = GetCurrentTargetLocation();
		bIsDecelerating = false;
		if (MovementComp.UseAccelerationForPathFollowing())
		{
			CurrentMoveInput = (currentTargetLocation - actorFeetLocation).normalized;
			if (MoveSegmentStartIndex >= DecelerationSegmentIndex)
			{
				Vector3 pathEndLocation = GetPathEndLocation();
				float num = Vector3.Distance(actorFeetLocation, pathEndLocation);
				if (num < CachedBrakingDistance)
				{
					bIsDecelerating = true;
					float num2 = Mathf.Clamp(num / CachedBrakingDistance, 0f, 1f);
					CurrentMoveInput *= num2;
				}
			}
			MovementComp.RequestPathMove(CurrentMoveInput);
		}
		else
		{
			Vector3 moveVelocity = (currentTargetLocation - actorFeetLocation) / deltaTime;
			int num3 = Path.corners.Length - 2;
			bool bForceMaxSpeed = MoveSegmentStartIndex < num3;
			MovementComp.RequestDirectMove(moveVelocity, bForceMaxSpeed);
		}
	}

	private Vector3 GetPathEndLocation()
	{
		if (Path.corners.Length == 0)
		{
			return AISystemDefine.InvalidLocation;
		}
		return Path.corners[Path.corners.Length - 1];
	}

	private bool IsValidIndex(int index)
	{
		if (index >= 0)
		{
			return index < Path.corners.Length;
		}
		return false;
	}

	private Vector3 GetCurrentTargetLocation()
	{
		return CurrentDestination;
	}

	protected virtual void SetMoveSegment(int SegmentStartIndex)
	{
		int num = SegmentStartIndex + 1;
		if (Path != null && IsValidIndex(SegmentStartIndex) && IsValidIndex(num))
		{
			MoveSegmentStartIndex = SegmentStartIndex;
			MoveSegmentEndIndex = num;
			CurrentDestination = Path.corners[MoveSegmentEndIndex];
			Vector3 vector = Path.corners[MoveSegmentStartIndex];
			Vector3 currentDestination = CurrentDestination;
			if (vector.Equals(currentDestination) && IsValidIndex(MoveSegmentEndIndex + 1))
			{
				MoveSegmentEndIndex++;
				CurrentDestination = Path.corners[MoveSegmentEndIndex];
				currentDestination = CurrentDestination;
			}
			CurrentAcceptanceRadius = ((Path.corners.Length == MoveSegmentEndIndex + 1) ? GetFinalAcceptanceRadius() : 0f);
			MoveSegmentDirection = (currentDestination - vector).normalized;
		}
	}

	protected void SetNextMoveSegment()
	{
		SetMoveSegment(GetNextPathIndex());
	}

	protected int GetNextPathIndex()
	{
		return MoveSegmentEndIndex;
	}

	protected int DetermineCurrentTargetPathPoint(int StartIndex)
	{
		return StartIndex + 1;
	}

	protected float GetFinalAcceptanceRadius()
	{
		return AcceptanceRadius;
	}

	public virtual void RequestMove(FAIMoveRequest RequestData, NavMeshPath InPath)
	{
		float num = ((RequestData.GetAcceptanceRadius() == DefaultAcceptanceRadius) ? MyDefaultAcceptanceRadius : RequestData.GetAcceptanceRadius());
		if (InPath == null || num < 0f || !UpdateMovementComponent())
		{
			return;
		}
		if (Status == EPathFollowingStatus.Type.Paused && Path != null && InPath == Path && DestinationActor == RequestData.GetGoalActor())
		{
			ResumeMove();
			return;
		}
		if (Status != EPathFollowingStatus.Type.Idle)
		{
			bStopMovementOnFinish = false;
			OnPathFinished(EPathFollowingResult.Type.Aborted, FPathFollowingResultFlags.Type.NewRequest);
		}
		bStopMovementOnFinish = true;
		Reset();
		Path = InPath;
		OriginalMoveRequestGoalLocation = (RequestData.GetGoalActor() ? RequestData.GetGoalActor().transform.position : RequestData.GetGoalLocation());
		AcceptanceRadius = num;
		bReachTestIncludesAgentRadius = RequestData.IsReachTestIncludingAgentRadius();
		bReachTestIncludesGoalRadius = RequestData.IsReachTestIncludingGoalRadius();
		SetDestinationActor(RequestData.GetGoalActor());
		SetAcceptanceRadius(num);
		UpdateDecelerationData();
		if (Path != null)
		{
			Status = EPathFollowingStatus.Type.Moving;
			int moveSegment = DetermineStartingPathPoint(InPath);
			SetMoveSegment(moveSegment);
		}
		else
		{
			Status = EPathFollowingStatus.Type.Waiting;
			coroutine_OnWaitingPathTimeout = StartCoroutine(OnWaitingPathTimeout());
		}
	}

	public IEnumerator OnWaitingPathTimeout()
	{
		yield return new WaitForSeconds(WaitingTimeout);
		if (Status == EPathFollowingStatus.Type.Waiting)
		{
			OnPathFinished(EPathFollowingResult.Type.Invalid, FPathFollowingResultFlags.Type.None);
		}
	}

	protected virtual void OnPathFinished(FPathFollowingResult Result)
	{
		Reset();
		OnRequestFinished?.Invoke(Result);
	}

	protected void OnPathFinished(EPathFollowingResult.Type ResultCode, FPathFollowingResultFlags.Type ExtraResultFlags)
	{
		OnPathFinished(new FPathFollowingResult(ResultCode, ExtraResultFlags));
	}

	protected virtual void OnSegmentFinished()
	{
	}

	protected virtual int DetermineStartingPathPoint(NavMeshPath ConsideredPath)
	{
		int num = -1;
		if (ConsideredPath != null)
		{
			if (MoveSegmentStartIndex != 0 && MoveSegmentEndIndex != 1 && ConsideredPath != null)
			{
				num = MoveSegmentStartIndex;
			}
			if ((bool)MovementComp && num == -1)
			{
				if (ConsideredPath.corners.Length > 2)
				{
					Vector3 actorFeetLocation = MovementComp.GetActorFeetLocation();
					Vector3 vector = ConsideredPath.corners[0];
					Vector3 vector2 = ConsideredPath.corners[1];
					float sqrMagnitude = (actorFeetLocation - vector).sqrMagnitude;
					float sqrMagnitude2 = (actorFeetLocation - vector2).sqrMagnitude;
					num = (((!Math.IsNearlyEqual(sqrMagnitude, sqrMagnitude2)) ? (!(sqrMagnitude < sqrMagnitude2)) : (!(Mathf.Abs(actorFeetLocation.y - vector.y) < Mathf.Abs(actorFeetLocation.y - vector2.y)))) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
			}
		}
		return num;
	}

	private void SetDestinationActor(GameObject InDestinationActor)
	{
		DestinationActor = InDestinationActor;
	}

	private void SetAcceptanceRadius(float InAcceptanceRadius)
	{
		AcceptanceRadius = InAcceptanceRadius;
		if (Path != null && AISystemDefine.IsValidLocation(OriginalMoveRequestGoalLocation))
		{
			PreciseAcceptanceRadiusCheckStartNodeIndex = FindPreciseAcceptanceRadiusTestsStartNodeIndex(Path, OriginalMoveRequestGoalLocation);
		}
	}

	private int FindPreciseAcceptanceRadiusTestsStartNodeIndex(NavMeshPath PathInstance, Vector3 GoalLocation)
	{
		float finalAcceptanceRadius = GetFinalAcceptanceRadius();
		int result = int.MaxValue;
		Vector3[] corners = PathInstance.corners;
		if (corners.Length > 1)
		{
			int num = corners.Length - 1;
			Vector3 b = corners[num];
			for (num--; num >= 0; num--)
			{
				Vector3 vector = corners[num];
				if (Vector3.Distance(vector, b) > finalAcceptanceRadius)
				{
					result = num;
					break;
				}
				b = vector;
				result = num;
			}
		}
		return result;
	}

	protected virtual void UpdateDecelerationData()
	{
		if (MovementComp == null)
		{
			return;
		}
		float maxSpeed = MovementComp.GetMaxSpeed();
		bool flag = DecelerationSegmentIndex == -1;
		if (maxSpeed != CachedBrakingMaxSpeed)
		{
			float cachedBrakingDistance = CachedBrakingDistance;
			CachedBrakingDistance = MovementComp.GetPathFollowingBrakingDistance(maxSpeed);
			CachedBrakingMaxSpeed = maxSpeed;
			flag = flag || cachedBrakingDistance != CachedBrakingDistance;
		}
		if (!flag || Path == null)
		{
			return;
		}
		DecelerationSegmentIndex = 0;
		float num = 0f;
		for (int num2 = Path.corners.Length - 1; num2 > 0; num2--)
		{
			float num3 = Vector3.Distance(Path.corners[num2], Path.corners[num2 - 1]);
			num += num3;
			if (num > CachedBrakingDistance)
			{
				DecelerationSegmentIndex = num2 - 1;
				break;
			}
		}
	}

	protected virtual void ResumeMove()
	{
	}

	public virtual void AbortMove(FPathFollowingResultFlags.Type AbortFlags)
	{
		if (Status != EPathFollowingStatus.Type.Idle)
		{
			OnPathFinished(new FPathFollowingResult(EPathFollowingResult.Type.Aborted, AbortFlags & FPathFollowingResultFlags.Type.UserAbortFlagMask));
		}
	}

	protected virtual void SetMovementComponent(NavMovementComponent MoveComp)
	{
		MovementComp = MoveComp;
		if ((bool)MoveComp)
		{
			NavMeshAgent navMeshAgent = MoveComp.GetNavMeshAgent();
			MyDefaultAcceptanceRadius = navMeshAgent.radius * 0.1f;
		}
	}

	protected virtual bool UpdateMovementComponent(bool bForce = false)
	{
		if (MovementComp == null || bForce)
		{
			SetMovementComponent(gameObject.GetComponent<NavMovementComponent>());
		}
		return MovementComp != null;
	}

	protected virtual void UpdateCachedComponents()
	{
		UpdateMovementComponent(bForce: true);
	}

	public virtual void Initialize()
	{
		UpdateCachedComponents();
	}

	protected virtual void Reset()
	{
		MoveSegmentStartIndex = 0;
		DecelerationSegmentIndex = -1;
		Path = null;
		DestinationActor = null;
		CurrentDestination = Vector3.zero;
		AcceptanceRadius = MyDefaultAcceptanceRadius;
		bReachTestIncludesAgentRadius = true;
		bReachTestIncludesGoalRadius = true;
		bWalkingNavLinkStart = false;
		PreciseAcceptanceRadiusCheckStartNodeIndex = -1;
		OriginalMoveRequestGoalLocation = AISystemDefine.InvalidLocation;
		Status = EPathFollowingStatus.Type.Idle;
		if (coroutine_OnWaitingPathTimeout != null)
		{
			StopCoroutine(coroutine_OnWaitingPathTimeout);
		}
	}

	public EPathFollowingStatus.Type GetStatus()
	{
		return Status;
	}
}
