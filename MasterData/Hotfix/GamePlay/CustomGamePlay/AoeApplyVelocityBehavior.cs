using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.ApplyVelocity)]
public class AoeApplyVelocityBehavior : AoeBenchMarkBehavior
{
	private int directionType;

	private float speedNum;

	private float durationTime = 1f;

	private float gravityNum;

	private bool isOverOnGourd;

	private int moveConfigId;

	private bool bIsSetZeroSpeed;

	private int choseType = 1;

	private List<int> logicParamC = CollectionPool<List<int>, int>.Get();

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		moveConfigId = ((paramA.Count > 0) ? paramA[0] : 0);
		directionType = ((paramA.Count > 1) ? paramA[1] : 0);
		speedNum = ((paramA.Count > 2) ? ((float)paramA[2] / 1000f) : 0f);
		bIsSetZeroSpeed = paramA.Count > 3 && paramA[3] == 1;
		durationTime = ((paramA.Count > 4) ? ((float)paramA[4] / 1000f) : 0f);
		gravityNum = ((paramA.Count > 5) ? ((float)paramA[5] / 1000f) : 0f);
		isOverOnGourd = ((paramA.Count > 6 && paramA[6] == 1) ? true : false);
		choseType = ((paramC.Count <= 0) ? 1 : paramC[0]);
		logicParamC.Clear();
		logicParamC.AddRange(paramC);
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
				RealApplyVelocity(OwnerWorld, aoeDataInfoWithEntity.EntityInRange[i], aoeDataInfoWithEntity.OwnerId);
			}
		}
	}

	private void RealApplyVelocity(World world, uint targetEntityId, uint casterEntityId)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(targetEntityId);
		if (entity != null)
		{
			float3 realDirection = GetRealDirection(world, targetEntityId, casterEntityId);
			realDirection = math.normalizesafe(realDirection);
			realDirection *= speedNum;
			if (GetMoveConfig(moveConfigId) is AdditiveCustomVelocityMoveConfig additiveCustomVelocityMoveConfig && MoveUtil.GetCustomMovementConfigData(world, entity, additiveCustomVelocityMoveConfig) is CustomOverrideVelocityMovementConfig customOverrideVelocityMovementConfig)
			{
				CustomVelocityConfig customVelocity = additiveCustomVelocityMoveConfig.customVelocity;
				customVelocity.customVelocity = realDirection;
				customVelocity.duration = durationTime;
				customVelocity.useOverrideGravity = gravityNum > 0f;
				customVelocity.overrideGravity = gravityNum * float3.up * -1f;
				customVelocity.stopOnGroundHit = isOverOnGourd;
				customOverrideVelocityMovementConfig.customVelocity = customVelocity;
				MoveUtil.ChangeMoveState(world, entity, casterEntityId, additiveCustomVelocityMoveConfig, customOverrideVelocityMovementConfig);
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
			return math.cross(float6, float5) * num + float6 * num2 + float5 * num3;
		}
		return float5;
	}

	private MovementConfigBase? GetMoveConfig(int moveConfigId)
	{
		return MoveUtil.GetMoveConfigById(OwnerWorld, moveConfigId);
	}
}
