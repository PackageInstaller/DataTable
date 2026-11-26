using System.Collections.Generic;
using Azur.Gameplay.GeometricPathFramework;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public static class DoMoveExtension
{
	public static DoMoveHandler DoMoveToPoint(this AliveEntity entity, Vector3 point, bool isHeatMapAvoid, EntityHandle tarEntity, bool isStuckChangeDir = true)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveTo(point, isHeatMapAvoid, tarEntity, DoMoveSystem.PostPipelineType.Tank, isStuckChangeDir);
		}
		return null;
	}

	public static DoMoveHandler DoMoveToPoint(this AliveEntity entity, Vector3 point, DoMoveSystem.PostPipelineType postPipelineType = DoMoveSystem.PostPipelineType.Tank)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveTo(point, postPipelineType);
		}
		return null;
	}

	public static DoMoveHandler DoMoveToPointExact(this AliveEntity entity, Vector3 point, DoMoveSystem.PostPipelineType postPipelineType = DoMoveSystem.PostPipelineType.Exact)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveTo(point, postPipelineType);
		}
		return null;
	}

	public static DoMoveHandler DoMoveDirection(this AliveEntity entity, Vector3 direction, bool isHeatMapAvoid = false, bool isAvoidBarrier = false)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveWithDirection(direction, DoMoveSystem.PostPipelineType.Tank, isHeatMapAvoid, isAvoidBarrier);
		}
		return null;
	}

	public static DoMoveHandler DoMoveEngage(this AliveEntity entity, EngageMove.MoveType moveType, Vector3 typeData, EntityHandle lookAtEntity, EntityHandle tarEntity = null, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Tank, bool isHeatMapAvoid = false)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveWithEngage(ppType, moveType, typeData, lookAtEntity, tarEntity, isHeatMapAvoid);
		}
		return null;
	}

	public static DoMoveHandler DoMoveFollow(this AliveEntity entity, Entity tarEntity = null, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Follow)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveWithFollow(ppType, tarEntity);
		}
		return null;
	}

	public static DoMoveHandler DoMoveFloatGun(this AliveEntity entity, Entity tarEntity = null, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.FloatGun)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveFloatGun(ppType, tarEntity);
		}
		return null;
	}

	public static DoMoveHandler DoMoveRootMotion(this AliveEntity entity, Vector3 point, bool isHeatMapAvoid, EntityHandle tarEntity)
	{
		if (entity.movementProvider != null)
		{
			return entity.movementProvider.MoveWithRootMotion(point, isHeatMapAvoid, tarEntity);
		}
		return null;
	}

	public static DoMoveHandler DoMoveToWorldPoint(this AliveEntity entity, Vector3 point, bool isCloseRVO = false, Entity tarEntity = null, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.World)
	{
		if (entity.movementProvider != null)
		{
			entity.movementProvider.ClearPipelineParams();
			return entity.movementProvider.MoveToWorldPoint(point, isCloseRVO, tarEntity, ppType);
		}
		return null;
	}

	public static DoMoveHandler DoConfiguredGeometricPathMove(this AliveEntity entity, List<Vector3> positions, List<Vector3> forwardDirs, List<PathSegmentType> incomingSegmentTypes, float startCoverage = 0f)
	{
		if (entity.movementProvider == null)
		{
			return null;
		}
		entity.movementProvider.ClearPipelineParams();
		return entity.movementProvider.MoveAlongConfiguredGeometricPath(positions, forwardDirs, incomingSegmentTypes, startCoverage);
	}

	public static DoMoveHandler DoCommmonGeometricPathMove(this AliveEntity entity, List<BasePathSegment> pathSegments, Vector3 initPosition, Vector3 initForward, int startIndex = 0, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Simple)
	{
		if (entity.movementProvider != null)
		{
			entity.movementProvider.ClearPipelineParams();
			return entity.movementProvider.MoveAlongCommonGeometricPath(pathSegments, initPosition, initForward, startIndex, ppType);
		}
		return null;
	}

	public static DoMoveHandler DoInfiniteCircleMove(this AliveEntity entity, Vector3 center, float radius, Vector3 circleUp, DoMoveSystem.PostPipelineType ppType = DoMoveSystem.PostPipelineType.Simple)
	{
		if (entity.movementProvider != null)
		{
			entity.movementProvider.ClearPipelineParams();
			return entity.movementProvider.MoveAlongInfiniteCircle(center, radius, circleUp, ppType);
		}
		return null;
	}
}
