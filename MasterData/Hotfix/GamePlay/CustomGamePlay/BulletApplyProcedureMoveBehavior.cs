using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.ApplyProcedureMove, 10)]
public class BulletApplyProcedureMoveBehavior : BulletBenchMarkBehaviorBase
{
	private MovementConfigBase? moveConfigs;

	private int directionType;

	private int choseType = 1;

	private List<int> logicParamC;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		int configId = ((paramA.Count > 0) ? paramA[0] : 0);
		moveConfigs = MoveUtil.GetMoveConfigById(OwnerWorld, configId);
		directionType = ((paramA.Count > 1) ? paramA[1] : 0);
		choseType = ((paramC.Count <= 0) ? 1 : paramC[0]);
		logicParamC = paramC;
	}

	protected override void OnReset()
	{
		logicParamC = null;
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		BulletDataComponent component = OwnerWorld.GetEntity(BulletEntityId).GetComponent<BulletDataComponent, Game>();
		if (bulletBehaviorType == EBulletBehaviorType.EBulletOnHit)
		{
			ImpactInfo impactInfo = component.hitResultList[0];
			ApplyProcedureMove(OwnerWorld, impactInfo.HitEntityId, component.OwnerEntityId);
		}
	}

	private void ApplyProcedureMove(World world, uint targetEntityId, uint casterEntityId)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null)
		{
			float3 realDirection = GetRealDirection(OwnerWorld, targetEntityId, casterEntityId);
			if (moveConfigs != null && moveConfigs is DisplacementCurveMoveConfig movementConfigBase && MoveUtil.GetCustomMovementConfigData(world, entity, moveConfigs) is CustomDisplacementCurveConfig customDisplacementCurveConfig)
			{
				customDisplacementCurveConfig.config.customMoveRotationEuler = math.degrees(quaternion.LookRotation(realDirection, float3.up).ToEular());
				MoveUtil.ChangeMoveState(world, entity, casterEntityId, movementConfigBase);
			}
		}
	}

	private float3 GetRealDirection(World world, uint targetEntityId, uint casterEntityId)
	{
		float3 float5 = float3.forward;
		Entity entity = world.GetEntity(targetEntityId);
		Entity entity2 = world.GetEntity(casterEntityId);
		if (entity == null || entity2 == null)
		{
			return float5;
		}
		BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
		BaseCombatActorComponent component2 = entity2.GetComponent<BaseCombatActorComponent, Game>();
		if (component != null && component2 != null)
		{
			if (directionType == 0)
			{
				float5 = component2.BaseCombatActor.GetLogicPos() - component.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = BDUtils.NormalizeSafe(float5);
			}
			else if (directionType == 1)
			{
				float5 = component.BaseCombatActor.GetLogicPos() - component2.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = BDUtils.NormalizeSafe(float5);
			}
			else if (directionType == 2)
			{
				float5 = world.GetEntity(BulletEntityId).GetComponent<BulletDataComponent, Game>().ForwardVector;
			}
		}
		if (logicParamC.Count > 0)
		{
			float num = ((logicParamC.Count > 1) ? ((float)logicParamC[1] / 1000f) : 0f);
			float num2 = ((logicParamC.Count > 2) ? ((float)logicParamC[2] / 1000f) : 0f);
			float num3 = ((logicParamC.Count > 3) ? ((float)logicParamC[3] / 1000f) : 0f);
			float3 float6 = float3.up;
			if (choseType == 0 && world.GetEntity(targetEntityId) != null && component != null)
			{
				float6 = component.BaseCombatActor.GetLogicUpVector();
			}
			return math.cross(float6, float5) * num + float6 * num2 + float5 * num3;
		}
		return float5;
	}
}
