#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.AI;
using cfg.AI;
using cfg.common;

namespace CSnap.Core;

public class MonsterNavMeshAgent : INavigationAgent, INavigation, IOffMeshLink, INavigationSpecialPathTraverser, INavigationPathTraverser
{
	public delegate void MoveFinishDelegate(bool success);

	protected NavMeshAgent navAgent;

	protected MonsterMovementDataComponent MoveData;

	private NavMeshPath m_CachePath;

	protected Entity OwnerEntity;

	protected World World;

	protected MonsterRotationDataComponent RotData;

	protected VelocityComponent VelocityComponent;

	protected TransformPositionComponent mTransformPositionComponent;

	protected ENavMeshMoveType NavMeshMoveType;

	protected IKccAgent KccAgent;

	public MoveFinishDelegate OnMoveFinishEvent;

	private INavigationPath m_NavigationPath;

	private bool m_bIsTraversing;

	private Vector3 m_OffMeshLinkMoveDir;

	private float m_CacheOffMeshLinkSpeed;

	private FNavigationLink m_Link;

	private float3 sampledStart;

	private float3 sampledEnd;

	private float elapsedTraverseTime;

	private float traverseLinkDuration;

	private float traverseSpeed;

	private AISpecialNavigationComponent m_SpecialNavigationComponent;

	public bool EnableTraverseLink { get; set; } = true;

	protected AISpecialNavigationComponent SpecialNavigationComponent
	{
		get
		{
			if (m_SpecialNavigationComponent == null)
			{
				m_SpecialNavigationComponent = OwnerEntity.GetComponent<AISpecialNavigationComponent, Game>();
			}
			return m_SpecialNavigationComponent;
		}
	}

	public MonsterNavMeshAgent(World world, Entity ownerEntity, IKccAgent kccAgent)
	{
		m_CachePath = new NavMeshPath();
		World = world;
		OwnerEntity = ownerEntity;
		KccAgent = kccAgent;
		MoveData = ownerEntity.GetComponent<MonsterMovementDataComponent, Game>();
		VelocityComponent = ownerEntity.GetComponent<VelocityComponent, Game>();
		mTransformPositionComponent = ownerEntity.GetComponent<TransformPositionComponent, Game>();
		NavMeshMoveType = ENavMeshMoveType.NavMesh;
		navAgent = KccAgent.GetNavMeshAgent;
		MonsterInfoComponent component = ownerEntity.GetComponent<MonsterInfoComponent>();
		if (!component.HasInitialized)
		{
			Log.Error($"[Monster][AI]怪物Id:{ownerEntity.ID}数据初始化因此导航初始化失败");
			return;
		}
		MonsterProperty baseProperty = component.BaseProperty;
		NavMeshBuildSettings settingsByIndex = NavMesh.GetSettingsByIndex(component.TypeInfo.AgentTypeId);
		if (settingsByIndex.agentRadius > 0f)
		{
			int agentTypeID = settingsByIndex.agentTypeID;
			navAgent.agentTypeID = agentTypeID;
			navAgent.radius = settingsByIndex.agentRadius;
			navAgent.height = settingsByIndex.agentHeight;
		}
		else
		{
			Log.Error($"[AI][Monster]导航代理Id:{component.TypeInfo.AgentTypeId}," + "导航代理半径小于等于0或者导航Id填写错误无法获取导航代理配置，请检查导航代理Id");
		}
		navAgent.speed = baseProperty.Movement.WalkSpeed;
		navAgent.angularSpeed = baseProperty.Rotation.NotMovingRotationSpeed;
		navAgent.autoBraking = true;
		navAgent.autoRepath = true;
		navAgent.updatePosition = true;
		navAgent.updateRotation = true;
		navAgent.autoTraverseOffMeshLink = false;
		navAgent.areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
		RotData = OwnerEntity.GetComponent<MonsterRotationDataComponent>();
	}

	public virtual bool MoveToDestination(float3 destination, int status = 0)
	{
		if (!AIUtility.IsValidLocation(destination) || !navAgent.isOnNavMesh)
		{
			return false;
		}
		if (!navAgent.SetDestination(destination.ToVector3()))
		{
			return navAgent.remainingDistance <= navAgent.stoppingDistance;
		}
		return true;
	}

	public virtual bool PauseMovement()
	{
		navAgent.isStopped = true;
		return true;
	}

	public virtual bool ResumeMovement()
	{
		navAgent.isStopped = false;
		return true;
	}

	public virtual bool StopMovement()
	{
		if (navAgent.isOnNavMesh)
		{
			navAgent.ResetPath();
		}
		return true;
	}

	public virtual bool HasArrived()
	{
		if (IsPathFollowing())
		{
			if (!IsPathPending() && navAgent.remainingDistance <= navAgent.stoppingDistance)
			{
				return true;
			}
			return false;
		}
		return navAgent.remainingDistance <= navAgent.stoppingDistance;
	}

	public virtual bool SamplePosition(float3 originPosition, out float3 samplePosition)
	{
		float num = Mathf.Max(2f, navAgent.height);
		bool flag = false;
		NavMeshHit sampleHit = default;
		for (int num2 = 3; num2 >= 1; num2--)
		{
			float num3 = num / (float)num2;
			Vector3 vector = Vector3.down * num3 / num2;
			Vector3 originPosition2 = originPosition.ToVector3() + vector;
			flag = SamplePositionImpl(originPosition2, num3 * 2f, navAgent.areaMask, out sampleHit);
			if (flag)
			{
				break;
			}
		}
		samplePosition = (flag ? sampleHit.position.ToFloat3() : AIUtility.InvalidLocation);
		return flag;
	}

	protected bool SamplePositionImpl(Vector3 originPosition, float sampleDistance, int areaMask, out NavMeshHit sampleHit)
	{
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = navAgent.agentTypeID,
			areaMask = areaMask
		};
		return NavMesh.SamplePosition(originPosition, out sampleHit, sampleDistance, filter);
	}

	public virtual float3 GetMovementDirection()
	{
		return navAgent.velocity.ToFloat3();
	}

	public virtual bool SetMovementDirection(float3 movementDirection)
	{
		return MoveToDestination(navAgent.transform.position.ToFloat3() + movementDirection);
	}

	public virtual float GetMaxSpeed()
	{
		return navAgent.speed;
	}

	public virtual float GetRotationSpeed()
	{
		float3 velocity = GetVelocity();
		bool flag = new Vector3(velocity.x, 0f, velocity.z).magnitude > 0.1f;
		bool flag2 = GetSimulatedInput().ToVector2().magnitude > 0.1f;
		float num = 0f;
		num = ((!(flag | flag2)) ? RotData.NotMovingRotationSpeed : RotData.RotationSpeed);
		SetRotationSpeed(num);
		return num;
	}

	public virtual void SetRotationSpeed(float newRotationSpeed)
	{
		navAgent.angularSpeed = newRotationSpeed;
	}

	public virtual void SetSpeed(float newSpeed)
	{
		float num = 1f + GamePlayStaticUtils.GetFinalPropertyValue(World, OwnerEntity.ID, EPropertyEnum.MoveSpeedRate);
		navAgent.speed = newSpeed * num;
	}

	public void ShutDown()
	{
		OwnerEntity = null;
		KccAgent = null;
	}

	public virtual float3 GetDesiredVelocity()
	{
		return navAgent.desiredVelocity.ToFloat3();
	}

	public virtual float3 GetVelocity()
	{
		return navAgent.velocity.ToFloat3();
	}

	public void SetVelocity(float3 velocity)
	{
		navAgent.velocity = velocity.ToVector3();
	}

	public virtual float GetAcceleration()
	{
		return navAgent.acceleration;
	}

	public virtual float3 GetDesiredAcceleration()
	{
		return navAgent.desiredVelocity.normalized.ToFloat3() * navAgent.acceleration;
	}

	public virtual bool IsOrientToMovement()
	{
		return navAgent.updateRotation;
	}

	public virtual void SetOrientToMovement(bool enable = false)
	{
		if (enable)
		{
			SetRotationSpeed(RotData.RotationSpeed);
		}
		navAgent.updateRotation = enable;
	}

	public virtual bool IsPathFollowing()
	{
		if (navAgent.pathStatus != NavMeshPathStatus.PathComplete || (!navAgent.hasPath && !(Vector3.SqrMagnitude(navAgent.desiredVelocity) > Mathf.Epsilon)) || navAgent.isStopped)
		{
			return IsPathPending();
		}
		return true;
	}

	public virtual void SetEnable(bool enable)
	{
		navAgent.enabled = enable;
	}

	public virtual float GetStoppingDistance()
	{
		return navAgent.stoppingDistance;
	}

	public virtual void SetStoppingDistance(float newValue)
	{
		navAgent.stoppingDistance = newValue;
	}

	public AIGait GetGait()
	{
		return MoveData.Gait;
	}

	public bool SetGait(AIGait newGait)
	{
		MoveData.Gait = newGait;
		SetSpeed(GetSpeedByGait(newGait));
		return true;
	}

	public float GetSpeedByGait(AIGait gait)
	{
		switch (gait)
		{
		case AIGait.Walk:
			return MoveData.WalkSpeed;
		case AIGait.Run:
			return MoveData.RunSpeed;
		case AIGait.Sprint:
		case AIGait.Fly:
			return MoveData.SprintSpeed;
		default:
			return -1f;
		}
	}

	public void OnMoveFinish(bool success)
	{
		OnMoveFinishEvent?.Invoke(success);
	}

	public virtual bool Warp(float3 newPosition)
	{
		return navAgent.Warp(newPosition.ToVector3());
	}

	public virtual bool WarpHorizontal(float3 newPosition)
	{
		return navAgent.Warp(newPosition.ToVector3());
	}

	public virtual bool GetPathDistance(float3 from, float3 dest, out float distance, bool sample = true)
	{
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			areaMask = navAgent.areaMask,
			agentTypeID = navAgent.agentTypeID
		};
		distance = 0f;
		if (!SamplePosition(from, out var samplePosition))
		{
			_ = from.y;
			_ = -50f;
			return false;
		}
		if (!SamplePosition(dest, out var samplePosition2))
		{
			return false;
		}
		if (!NavMesh.CalculatePath(samplePosition.ToVector3(), samplePosition2.ToVector3(), filter, m_CachePath))
		{
			Log.Warning($"[AI][Monster] GetPathDistance 计算路径失败, EntityId:{OwnerEntity.ID}");
			return false;
		}
		if (m_CachePath.status == NavMeshPathStatus.PathInvalid)
		{
			Log.Warning($"[AI][Monster] GetPathDistance 计算出的路径非法, EntityId:{OwnerEntity.ID}");
			return false;
		}
		Vector3[] corners = m_CachePath.corners;
		for (int i = 0; i < corners.Length - 1; i++)
		{
			distance += Vector3.Distance(corners[i], corners[i + 1]);
		}
		return true;
	}

	public virtual bool IsOnGround()
	{
		return navAgent.isOnNavMesh;
	}

	public virtual float2 GetSimulatedInput()
	{
		float3 desiredVelocity = GetDesiredVelocity();
		return new float2(desiredVelocity.x, desiredVelocity.z);
	}

	public FNavigationAgentSetting GetSetting()
	{
		NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(navAgent.agentTypeID);
		return new FNavigationAgentSetting
		{
			AgentRadius = settingsByID.agentRadius,
			AgentHeight = settingsByID.agentHeight,
			AgentSlope = settingsByID.agentSlope,
			AgentClimb = settingsByID.agentClimb
		};
	}

	public bool IsPathPending()
	{
		return navAgent.pathPending;
	}

	public virtual void ExecuteAgent()
	{
	}

	public virtual void MonoUpdateAgent(float deltaTime)
	{
	}

	public float GetRemainingDistance()
	{
		return navAgent.remainingDistance;
	}

	public float3 GetNextPosition()
	{
		return navAgent.nextPosition.ToFloat3();
	}

	public void SetAgentRadius(float radius)
	{
		navAgent.radius = radius;
	}

	public void ResetAgentRadius()
	{
		NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(navAgent.agentTypeID);
		navAgent.radius = settingsByID.agentRadius;
	}

	public virtual void OnShutdown()
	{
	}

	public void CompleteOffMeshLink()
	{
		navAgent.CompleteOffMeshLink();
		KccAgent.ResumeMonsterCommonBrain();
	}

	public float3 GetStartPos()
	{
		if (GetIsOnOffMeshLink())
		{
			return navAgent.currentOffMeshLinkData.startPos.ToFloat3();
		}
		return float3.zero;
	}

	public float3 GetEndPos()
	{
		if (GetIsOnOffMeshLink())
		{
			return navAgent.currentOffMeshLinkData.endPos.ToFloat3();
		}
		return float3.zero;
	}

	public bool GetIsOnOffMeshLink()
	{
		return navAgent.isOnOffMeshLink;
	}

	public void OnOffMeshLinkStart()
	{
		KccAgent.PauseMonsterCommonBrain();
	}

	public virtual float GetGravity()
	{
		return 9.8f;
	}

	public INavigationSpecialPath GetTraversingSpecialPath()
	{
		return (INavigationSpecialPath)m_NavigationPath;
	}

	public INavigationPath GetTraversingPath()
	{
		return m_NavigationPath;
	}

	public bool Traverse(INavigationSpecialPath specialPath)
	{
		m_NavigationPath = specialPath;
		if (specialPath.SpecialPathType == ENavigationSpecialPathType.Link)
		{
			if (!CanTraverse(specialPath))
			{
				return false;
			}
			m_bIsTraversing = true;
			specialPath.Traverse(this);
			SpecialNavigationComponent.LinkTraverseType = m_Link.LinkTraverseType;
			SpecialNavigationComponent.SpecialPathType = m_Link.SpecialPathType;
			SpecialNavigationComponent.Duration = traverseLinkDuration;
		}
		return false;
	}

	public bool EndTraverse(INavigationSpecialPath specialPath)
	{
		bool result = false;
		if (IsTraversingLink())
		{
			navAgent.CompleteOffMeshLink();
			specialPath.EndTraverse(this);
			result = true;
		}
		m_bIsTraversing = false;
		m_NavigationPath = null;
		return result;
	}

	public bool IsTraversingLink()
	{
		if (m_bIsTraversing && m_NavigationPath != null)
		{
			return GetTraversingSpecialPath().SpecialPathType == ENavigationSpecialPathType.Link;
		}
		return false;
	}

	protected virtual bool CanTraverse(INavigationSpecialPath specialPath)
	{
		if (specialPath.CurrentTraverserNum >= specialPath.MaxTraverserNum)
		{
			return false;
		}
		if (IsTraversingLink())
		{
			return false;
		}
		return true;
	}

	protected virtual void OnTraverseStart()
	{
		elapsedTraverseTime = 0f;
		KccAgent.PauseMonsterCommonBrain();
		KccAgent.SetAgentRotation(quaternion.LookRotationSafe(math.normalize(m_Link.End - m_Link.Start), float3.up));
		SamplePosition(m_Link.Start, out sampledStart);
		SamplePosition(m_Link.End, out sampledEnd);
	}

	protected virtual void OnTraverseEnd(bool interrupt = false)
	{
		if (!interrupt)
		{
			KccAgent.ResumeMonsterCommonBrain();
			KccAgent.SetAgentPosition(sampledEnd);
		}
		NavMeshMoveType = ENavMeshMoveType.NavMesh;
	}

	protected void CheckOnOffMeshLink(float deltaTime)
	{
		if (!EnableTraverseLink)
		{
			return;
		}
		if (PawnUtil.IsDead(OwnerEntity))
		{
			EndTraverse(GetTraversingSpecialPath());
			OnTraverseEnd(interrupt: true);
		}
		else if (navAgent.isOnOffMeshLink || IsTraversingLink())
		{
			float3 agentPosition = KccAgent.GetAgentPosition();
			if (NavMeshMoveType == ENavMeshMoveType.NavMesh)
			{
				m_OffMeshLinkMoveDir = (m_Link.End - agentPosition).ToVector3().normalized;
				m_Link = new FNavigationLink(0f, 9999f, ENavigationLinkTraverseType.Across, navAgent.currentOffMeshLinkData);
				traverseSpeed = GetTraverseSpeed();
				traverseLinkDuration = GetTraverseDuration(agentPosition.ToVector3(), m_Link.End.ToVector3(), traverseSpeed);
				Traverse(m_Link);
				OnTraverseStart();
			}
			agentPosition = KccAgent.GetAgentPosition();
			KccAgent.SetAgentPosition(Vector3.MoveTowards(agentPosition.ToVector3(), m_Link.End.ToVector3(), deltaTime * traverseSpeed).ToFloat3());
			elapsedTraverseTime += deltaTime;
			NavMeshMoveType = ENavMeshMoveType.OffMeshLink;
			Vector3.Distance(agentPosition.ToVector3(), m_Link.End.ToVector3());
			if (Vector3.Distance(agentPosition.ToVector3(), m_Link.End.ToVector3()) < 0.1f)
			{
				EndTraverse(GetTraversingSpecialPath());
				OnTraverseEnd();
			}
		}
		else
		{
			NavMeshMoveType = ENavMeshMoveType.NavMesh;
		}
	}

	protected float GetTraverseSpeed()
	{
		return GetMaxSpeed();
	}

	protected float GetTraverseDuration(Vector3 start, Vector3 end, float speed)
	{
		if (speed == 0f)
		{
			return 0f;
		}
		return Vector3.Distance(start, end) / speed;
	}

	protected bool HasReachOffMeshLinkEnd()
	{
		if (!navAgent.isOnOffMeshLink)
		{
			return false;
		}
		float3 agentPosition = KccAgent.GetAgentPosition();
		float num = Vector3.Distance(agentPosition.ToVector3(), m_Link.End.ToVector3());
		Vector3 normalized = (m_Link.End.ToVector3() - agentPosition.ToVector3()).normalized;
		IDebugToolService service = World.GetService<IDebugToolService>("DebugToolService");
		service.DrawLine(agentPosition, m_Link.End, DebugColor.kColorGreen, 1f);
		service.DrawLine(agentPosition, agentPosition + m_OffMeshLinkMoveDir.ToFloat3(), DebugColor.kColorBlue, 1f);
		bool flag = Vector3.Dot(normalized, m_OffMeshLinkMoveDir) < -0.5f;
		bool num2 = (num < 0.01f) | flag;
		m_OffMeshLinkMoveDir = normalized;
		if (num2)
		{
			navAgent.CompleteOffMeshLink();
		}
		return num2;
	}
}
