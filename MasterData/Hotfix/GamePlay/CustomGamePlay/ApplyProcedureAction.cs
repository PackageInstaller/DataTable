#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ApplyProcedureAction)]
public class ApplyProcedureAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealApplyProcedureAction(OwnerWorld, list[i].ID, entityId, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealApplyProcedureAction(OwnerWorld, num, entityId, Config);
		}
	}

	private void RealApplyProcedureAction(World world, uint targetEntityId, uint casterEntityId, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null || (entity.HasTag(1003) && world.IsRunningClient() && !world.IsStandalone) || (entity.HasTag(1001) && world.IsRunningClient() && !entity.IsAutonomousEntity(world)))
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(OwnerWorld, byIndex);
		int byIndex2 = Config.ActionParamA.GetByIndex(1);
		int byIndex3 = Config.ActionParamC.GetByIndex(0, 1);
		float3 realDirection = GetRealDirection(world, targetEntityId, casterEntityId, byIndex2, byIndex3, Config);
		if (!(moveConfigById != null))
		{
			return;
		}
		CustomMovementConfigData customMovementConfigData = MoveUtil.GetCustomMovementConfigData(world, entity, moveConfigById);
		if (customMovementConfigData.isAdditiveMove)
		{
			if (customMovementConfigData.eMoveState != 2)
			{
				Log.Error($"[ApplyProcedureAction] id:{Config.Id} not support EAdditiveMoveState {customMovementConfigData.eMoveState}");
				return;
			}
			(customMovementConfigData as CustomDisplacementCurveConfig).config.customMoveRotationEuler = math.degrees(quaternion.LookRotationSafe(realDirection, float3.up).ToEular());
		}
		else
		{
			EMoveState eMoveState = (EMoveState)customMovementConfigData.eMoveState;
			if (eMoveState - 6 > EMoveState.Walk && eMoveState != EMoveState.CommonProceduralMove)
			{
				Log.Error($"[ApplyProcedureAction] id:{Config.Id} not support EMoveState {customMovementConfigData.eMoveState}");
				return;
			}
			(customMovementConfigData as CustomDisplacementCurveConfig).config.customMoveRotationEuler = math.degrees(quaternion.LookRotationSafe(realDirection, float3.up).ToEular());
		}
		if (customMovementConfigData != null)
		{
			MoveUtil.ChangeMoveState(world, entity, casterEntityId, moveConfigById, customMovementConfigData);
		}
	}

	private float3 GetRealDirection(World world, uint targetEntityId, uint casterEntityId, int directionType, int choseType, SkillActionConfig Config)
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
			switch (directionType)
			{
			case 0:
				float5 = component2.BaseCombatActor.GetLogicPos() - component.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
				break;
			case 1:
				float5 = component.BaseCombatActor.GetLogicPos() - component2.BaseCombatActor.GetLogicPos();
				BDUtils.DistanceIgnoreSmallY(ref float5, entity);
				float5 = math.normalizesafe(float5);
				break;
			case 2:
				float5 = component2.BaseCombatActor.GetLogicForwardVector();
				float5 = math.normalizesafe(float5);
				break;
			}
		}
		if (Config.ActionParamC.Count > 0)
		{
			float num = (float)Config.ActionParamC.GetByIndex(1) * 0.001f;
			float num2 = (float)Config.ActionParamC.GetByIndex(2) * 0.001f;
			float num3 = (float)Config.ActionParamC.GetByIndex(3) * 0.001f;
			float3 float6 = float3.up;
			if (choseType == 0 && world.GetEntity(targetEntityId) != null && component != null)
			{
				float6 = component.BaseCombatActor.GetLogicUpVector();
			}
			float3 float7 = math.cross(float6, float5);
			if (directionType == 2)
			{
				bool flag = Config.ActionParamC.GetByIndex(4) == 1;
				bool flag2 = Config.ActionParamC.GetByIndex(5) == 1;
				float3 logicPos = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 logicPos2 = entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 y = math.normalizesafe(logicPos - logicPos2);
				if (flag && math.dot(float6, y) < 0f)
				{
					float6 *= -1f;
				}
				if (flag2 && math.dot(float7, y) < 0f)
				{
					float7 *= -1f;
				}
			}
			return float7 * num + float6 * num2 + float5 * num3;
		}
		return float5;
	}
}
