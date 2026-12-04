using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public abstract class AoeCheckRangeBehaviorBase : AoeBehaviorBase
{
	public abstract void CheckRange(ref List<uint> curInRangeList);

	protected bool CheckEntityIsBlockByObstacle(World world, Entity? checkEntity, float3 startPosition, int eTeam)
	{
		if (checkEntity == null)
		{
			return true;
		}
		CombatActor combatActor = checkEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
		if (combatActor == null)
		{
			return true;
		}
		float3 logicPos = combatActor.GetLogicPos();
		float num = (checkEntity.GetEntityActor<IEntityActor>() as IColliderDetail)?.GetHeight() ?? 0.4f;
		logicPos += new float3(0f, num / 2f, 0f);
		float3 float5 = math.normalize(logicPos - startPosition);
		ImpactInfo impactInfo = new ImpactInfo();
		for (int i = 0; i < 5; i++)
		{
			if (!world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, startPosition, logicPos, PhysicsLayerDefine.GetAoeObstacleFlag((ETeam)eTeam), ref impactInfo))
			{
				break;
			}
			if ((uint)impactInfo.HitEntityId == 0)
			{
				return true;
			}
			if ((uint)impactInfo.HitEntityId == checkEntity.ID)
			{
				return false;
			}
			if (AoeUtils.CheckEntityBlockAoeCheck(world, world.GetEntity(impactInfo.HitEntityId)))
			{
				return true;
			}
			startPosition = impactInfo.HitLocation + float5 * 0.05f;
		}
		return false;
	}
}
