using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.ApplyProcedureMove)]
public class AoeApplyProcedureMoveBehavior : AoeBenchMarkBehavior
{
	private MovementConfigBase? moveConfigs;

	private int directionType;

	private int choseType = 1;

	private List<int> logicParamC = CollectionPool<List<int>, int>.Get();

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		if (OwnerWorld != null)
		{
			int configId = ((paramA.Count > 0) ? paramA[0] : 0);
			moveConfigs = MoveUtil.GetMoveConfigById(OwnerWorld, configId);
			directionType = ((paramA.Count > 1) ? paramA[1] : 0);
			choseType = ((paramC.Count <= 0) ? 1 : paramC[0]);
			logicParamC.Clear();
			logicParamC.AddRange(paramC);
		}
	}

	public override void OnReset()
	{
		logicParamC.Clear();
	}

	public override void DoExecute(EAoeBehaviorType executeType)
	{
		if (OwnerWorld != null)
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
			AoeDataInfo aoeDataInfoWithEntity = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(entity.ID);
			for (int i = 0; i < aoeDataInfoWithEntity.EntityInRange.Count; i++)
			{
				ApplyProcedureMove(OwnerWorld, aoeDataInfoWithEntity.EntityInRange[i], aoeDataInfoWithEntity.OwnerId);
			}
		}
	}

	private void ApplyProcedureMove(World world, uint targetEntityId, uint casterEntityId)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null && (!entity.HasTag(1003) || !world.IsRunningClient() || world.IsStandalone) && (!entity.HasTag(1001) || !world.IsRunningClient() || entity.IsAutonomousEntity(world)))
		{
			float3 realDirection = GetRealDirection(world, targetEntityId, casterEntityId);
			if (moveConfigs != null && moveConfigs is DisplacementCurveMoveConfig movementConfigBase && MoveUtil.GetCustomMovementConfigData(world, entity, moveConfigs) is CustomDisplacementCurveConfig customDisplacementCurveConfig)
			{
				customDisplacementCurveConfig.config.customMoveRotationEuler = math.degrees(quaternion.LookRotation(realDirection, float3.up).ToEular());
				MoveUtil.ChangeMoveState(world, entity, casterEntityId, movementConfigBase, customDisplacementCurveConfig);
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
			AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
			if (directionType == 0)
			{
				float5 = component2.BaseCombatActor.GetLogicPos() - component.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
			}
			else if (directionType == 1)
			{
				float5 = component.BaseCombatActor.GetLogicPos() - component2.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
			}
			else if (directionType == 2)
			{
				float5 = singletonComponent.GetAoeDataInfoWithEntity(OwnerEntityId).ForwardVector;
			}
			else if (directionType == 3)
			{
				float3 logicPos = component.BaseCombatActor.GetLogicPos();
				float3 position = singletonComponent.GetAoeDataInfoWithEntity(OwnerEntityId).Position;
				float5 = logicPos - position;
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
			}
			else if (directionType == 4)
			{
				float3 logicPos2 = component.BaseCombatActor.GetLogicPos();
				float5 = singletonComponent.GetAoeDataInfoWithEntity(OwnerEntityId).Position - logicPos2;
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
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
			float3 float7 = math.cross(float6, float5);
			if (directionType == 2 && component != null)
			{
				bool num4 = logicParamC.Count > 4 && logicParamC[4] == 1;
				bool flag = logicParamC.Count > 5 && logicParamC[5] == 1;
				AllAoeDataComponent singletonComponent2 = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
				float3 logicPos3 = component.BaseCombatActor.GetLogicPos();
				AoeDataInfo aoeDataInfoWithEntity = singletonComponent2.GetAoeDataInfoWithEntity(OwnerEntityId);
				float3 y = math.normalizesafe(logicPos3 - aoeDataInfoWithEntity.Position);
				if (num4 && math.dot(float6, y) < 0f)
				{
					float6 *= -1f;
				}
				if (flag && math.dot(float7, y) < 0f)
				{
					float7 *= -1f;
				}
			}
			return float7 * num + float6 * num2 + float5 * num3;
		}
		return float5;
	}
}
