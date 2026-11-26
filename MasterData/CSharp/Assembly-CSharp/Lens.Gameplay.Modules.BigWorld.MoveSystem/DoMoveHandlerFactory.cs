using System.Collections.Generic;
using Azur.Gameplay.GeometricPathFramework;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public sealed class DoMoveHandlerFactory
{
	private EntityHandle m_entity;

	public DoMoveSystem m_system;

	public void Init(EntityHandle entity, DoMoveSystem _system)
	{
		m_entity = entity;
		m_system = _system;
	}

	public void UnInit()
	{
		m_entity = null;
		m_system = null;
	}

	public void ClearPipelineParams()
	{
		if (m_system != null)
		{
			m_system.MMovePipeLine.ResetParams();
		}
	}

	public DoMoveHandler MoveTo(Vector3 point, bool isHeatMapAvoid, EntityHandle tarEntity, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Tank, bool isStuckChangeDir = true)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(PathMove(point));
		list.Add(LookAtMoveDir());
		if (m_entity.entity.data.entityType != EEntityType.KiBo && m_entity.entity.data.entityType != EEntityType.KiBoMonster)
		{
			if (isStuckChangeDir)
			{
				list.Add(StuckedChangeMoveDirBehavior());
			}
			if (isHeatMapAvoid)
			{
				list.Add(HeatMapAvoid(tarEntity));
			}
		}
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveTo(Vector3 point, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Tank)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(KiboPathMove(point));
		list.Add(LookAtMoveDir());
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveWithDirection(Vector3 direction, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Tank, bool isHeatMapAvoid = false, bool isAvoidBarrier = false)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(DirectionMove(direction));
		list.Add(LookAtMoveDir());
		list.Add(StuckedChangeMoveDirBehavior());
		if (isHeatMapAvoid)
		{
			list.Add(HeatMapAvoid(null));
		}
		if (isAvoidBarrier)
		{
			list.Add(AvoidBarrierBehavior());
		}
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveWithEngage(DoMoveSystem.PostPipelineType ppType, EngageMove.MoveType moveType, Vector3 point, EntityHandle lookAtEntity, EntityHandle tarEntity, bool isHeatMapAvoid = false)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		if (ppType == DoMoveSystem.PostPipelineType.Tank)
		{
			list.Add(Engage(moveType, point, lookAtEntity));
			list.Add(LookAtTarget(lookAtEntity));
		}
		else
		{
			list.Add(Engage4(point, lookAtEntity));
			list.Add(LookAtMoveDir());
		}
		list.Add(StuckedChangeMoveDirBehavior());
		if (isHeatMapAvoid)
		{
			list.Add(HeatMapAvoid(tarEntity));
		}
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveWithFollow(DoMoveSystem.PostPipelineType ppType, Entity tarEntity)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(FollowEntityBehavior(tarEntity));
		list.Add(LookAtMoveDir());
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveFloatGun(DoMoveSystem.PostPipelineType ppType, Entity tarEntity)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(FloatGunBehavior(tarEntity));
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveWithRootMotion(Vector3 point, bool isHeatMapAvoid, EntityHandle tarEntity, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.RootMotion)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(MoveWithRootMotionBehavior(point));
		if (isHeatMapAvoid)
		{
			list.Add(HeatMapAvoid(tarEntity));
		}
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveToWorldPoint(Vector3 point, bool isCloseRVO, Entity tarEntity, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.World)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(WorldPathMove(point));
		list.Add(LookAtMoveDir());
		if (!isCloseRVO)
		{
			if (Macro.USE_WORLD_STUCK_CHANGE_DIR)
			{
				list.Add(DynamicChangeDir());
			}
			list.Add(MoveWithRVO());
		}
		list.Add(MoveWithWaitFSMState());
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveAlongConfiguredGeometricPath(List<Vector3> positions, List<Vector3> forwardDirs, List<PathSegmentType> incomingSegmentTypes, float startCoverage = 0f)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = DoMoveSystem.PostPipelineType.Simple;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		ConfiguredGeometricPathMoveBehavior configuredGeometricPathMoveBehavior = ClassManager.Get<ConfiguredGeometricPathMoveBehavior>();
		configuredGeometricPathMoveBehavior.Init(m_entity, m_system);
		configuredGeometricPathMoveBehavior.SetupPath(positions, forwardDirs, incomingSegmentTypes, startCoverage);
		list.Add(configuredGeometricPathMoveBehavior);
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveAlongCommonGeometricPath(List<BasePathSegment> pathSegments, Vector3 initPosition, Vector3 initForward, int startIndex = 0, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Simple)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(CommonGeometricPathMove(pathSegments, initPosition, initForward, startIndex));
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public DoMoveHandler MoveAlongInfiniteCircle(Vector3 center, float radius, Vector3 circleUp, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Simple)
	{
		DoMoveHandler doMoveHandler = ClassManager.Get<DoMoveHandler>();
		m_system.PostDataInterpolatedType = ppType;
		List<SteeringBehavior> list = doMoveHandler.CreateOrGetNewBehaviors();
		list.Add(InfiniteCirclePathMove(center, radius, circleUp));
		doMoveHandler.Init(this, list);
		m_system.AddBehavior(doMoveHandler);
		return doMoveHandler;
	}

	public void Stop(DoMoveHandler handler)
	{
		m_system.RemoveBehavior(handler);
	}

	public PathMoveBehavior PathMove(Vector3 dest)
	{
		PathMoveBehavior pathMoveBehavior = ClassManager.Get<PathMoveBehavior>();
		pathMoveBehavior.Init(m_entity, m_system);
		pathMoveBehavior.Destination = dest;
		return pathMoveBehavior;
	}

	public WorldPathMoveBehavior WorldPathMove(Vector3 dest)
	{
		WorldPathMoveBehavior worldPathMoveBehavior = ClassManager.Get<WorldPathMoveBehavior>();
		worldPathMoveBehavior.Init(m_entity, m_system);
		worldPathMoveBehavior.Destination = dest;
		return worldPathMoveBehavior;
	}

	public CommonGeometricPathMoveBehavior CommonGeometricPathMove(List<BasePathSegment> pathSegments, Vector3 initPosition, Vector3 initForward, int startIndex = 0)
	{
		CommonGeometricPathMoveBehavior commonGeometricPathMoveBehavior = ClassManager.Get<CommonGeometricPathMoveBehavior>();
		commonGeometricPathMoveBehavior.Init(m_entity, m_system);
		commonGeometricPathMoveBehavior.SetupPath(pathSegments, initPosition, initForward, startIndex);
		return commonGeometricPathMoveBehavior;
	}

	public InfiniteCirclePathMoveBehavior InfiniteCirclePathMove(Vector3 center, float radius, Vector3 circleUp)
	{
		InfiniteCirclePathMoveBehavior infiniteCirclePathMoveBehavior = ClassManager.Get<InfiniteCirclePathMoveBehavior>();
		infiniteCirclePathMoveBehavior.Init(m_entity, m_system);
		infiniteCirclePathMoveBehavior.SetupPath(center, radius, circleUp);
		return infiniteCirclePathMoveBehavior;
	}

	public EngageBehavior Engage(EngageMove.MoveType moveType, Vector3 dest, EntityHandle lookAtEntity)
	{
		EngageBehavior engageBehavior = ClassManager.Get<EngageBehavior>();
		engageBehavior.Init(m_entity, m_system);
		engageBehavior.EngageType = (int)moveType;
		engageBehavior.LookAtEntity = lookAtEntity;
		switch (moveType)
		{
		case EngageMove.MoveType.Direction:
			engageBehavior.Direction = dest;
			break;
		case EngageMove.MoveType.Entity:
		case EngageMove.MoveType.Position:
			engageBehavior.Destination = dest;
			break;
		default:
			Debug.LogError("Engage 没有选择类型！！");
			break;
		}
		return engageBehavior;
	}

	public EngageBehavior4 Engage4(Vector3 dest, EntityHandle lookAtEntity)
	{
		EngageBehavior4 engageBehavior = ClassManager.Get<EngageBehavior4>();
		engageBehavior.Init(m_entity, m_system);
		engageBehavior.LookAtEntity = lookAtEntity;
		engageBehavior.Destination = dest;
		return engageBehavior;
	}

	public DirectionMoveBehavior DirectionMove(Vector3 dir)
	{
		DirectionMoveBehavior directionMoveBehavior = ClassManager.Get<DirectionMoveBehavior>();
		directionMoveBehavior.Init(m_entity, m_system);
		directionMoveBehavior.Direction = dir;
		return directionMoveBehavior;
	}

	public LookAtMoveDirBehavior LookAtMoveDir()
	{
		LookAtMoveDirBehavior lookAtMoveDirBehavior = ClassManager.Get<LookAtMoveDirBehavior>();
		lookAtMoveDirBehavior.Init(m_entity, m_system);
		return lookAtMoveDirBehavior;
	}

	public AvoidHeatMapBehavior HeatMapAvoid(EntityHandle tarEntity)
	{
		AvoidHeatMapBehavior avoidHeatMapBehavior = ClassManager.Get<AvoidHeatMapBehavior>();
		avoidHeatMapBehavior.Init(m_entity, m_system);
		avoidHeatMapBehavior.TarEntity = tarEntity;
		return avoidHeatMapBehavior;
	}

	public LookAtTargetBehavior LookAtTarget(EntityHandle target)
	{
		LookAtTargetBehavior lookAtTargetBehavior = ClassManager.Get<LookAtTargetBehavior>();
		lookAtTargetBehavior.Init(m_entity, m_system);
		lookAtTargetBehavior.targetEntityId = target?.entity.data.entityId ?? (-1);
		return lookAtTargetBehavior;
	}

	public FollowEntityBehavior FollowEntityBehavior(Entity target)
	{
		FollowEntityBehavior followEntityBehavior = ClassManager.Get<FollowEntityBehavior>();
		followEntityBehavior.Init(m_entity, m_system);
		followEntityBehavior.targetEntityId = target?.data.entityId ?? (-1);
		return followEntityBehavior;
	}

	public FloatGunBehavior FloatGunBehavior(Entity target)
	{
		FloatGunBehavior floatGunBehavior = ClassManager.Get<FloatGunBehavior>();
		floatGunBehavior.Init(m_entity, m_system);
		floatGunBehavior.targetEntityId = target?.data.entityId ?? (-1);
		return floatGunBehavior;
	}

	public AvoidBarrierBehavior AvoidBarrierBehavior()
	{
		AvoidBarrierBehavior avoidBarrierBehavior = ClassManager.Get<AvoidBarrierBehavior>();
		avoidBarrierBehavior.Init(m_entity, m_system);
		return avoidBarrierBehavior;
	}

	public StuckedChangeMoveDirBehavior StuckedChangeMoveDirBehavior()
	{
		StuckedChangeMoveDirBehavior stuckedChangeMoveDirBehavior = ClassManager.Get<StuckedChangeMoveDirBehavior>();
		stuckedChangeMoveDirBehavior.Init(m_entity, m_system);
		return stuckedChangeMoveDirBehavior;
	}

	public MoveWithRootMotionBehavior MoveWithRootMotionBehavior(Vector3 dest)
	{
		MoveWithRootMotionBehavior moveWithRootMotionBehavior = ClassManager.Get<MoveWithRootMotionBehavior>();
		moveWithRootMotionBehavior.Init(m_entity, m_system);
		moveWithRootMotionBehavior.Destination = dest;
		return moveWithRootMotionBehavior;
	}

	public KiboPathMoveBehavior KiboPathMove(Vector3 dest)
	{
		KiboPathMoveBehavior kiboPathMoveBehavior = ClassManager.Get<KiboPathMoveBehavior>();
		kiboPathMoveBehavior.Init(m_entity, m_system);
		kiboPathMoveBehavior.Destination = dest;
		return kiboPathMoveBehavior;
	}

	public HomePetPathMoveBehavior HomePetPathMove(Vector3 dest)
	{
		HomePetPathMoveBehavior homePetPathMoveBehavior = ClassManager.Get<HomePetPathMoveBehavior>();
		homePetPathMoveBehavior.Init(m_entity, m_system);
		homePetPathMoveBehavior.Destination = dest;
		return homePetPathMoveBehavior;
	}

	public RVOBehavior MoveWithRVO()
	{
		RVOBehavior rVOBehavior = ClassManager.Get<RVOBehavior>();
		rVOBehavior.Init(m_entity, m_system);
		return rVOBehavior;
	}

	public DynamicChangeDirBehavior DynamicChangeDir()
	{
		DynamicChangeDirBehavior dynamicChangeDirBehavior = ClassManager.Get<DynamicChangeDirBehavior>();
		dynamicChangeDirBehavior.Init(m_entity, m_system);
		return dynamicChangeDirBehavior;
	}

	public ForceMoveInNavmeshBehavior ForceMoveInNavmesh()
	{
		ForceMoveInNavmeshBehavior forceMoveInNavmeshBehavior = ClassManager.Get<ForceMoveInNavmeshBehavior>();
		forceMoveInNavmeshBehavior.Init(m_entity, m_system);
		return forceMoveInNavmeshBehavior;
	}

	public WaitFSMStateBehavior MoveWithWaitFSMState()
	{
		WaitFSMStateBehavior waitFSMStateBehavior = ClassManager.Get<WaitFSMStateBehavior>();
		waitFSMStateBehavior.Init(m_entity, m_system);
		return waitFSMStateBehavior;
	}
}
