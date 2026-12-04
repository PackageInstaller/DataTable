using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ApplyVelocityAction)]
public class ApplyVelocityAction : SkillActionBase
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
					RealApplyVelocity(OwnerWorld, list[i].ID, entityId, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealApplyVelocity(OwnerWorld, num, entityId, Config);
		}
	}

	private void RealApplyVelocity(World world, uint targetEntityId, uint casterEntityId, SkillActionConfig Config)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null && (!entity.HasTag(1003) || !world.IsRunningClient() || world.IsStandalone) && (!entity.HasTag(1001) || !world.IsRunningClient() || entity.IsAutonomousEntity(world)))
		{
			int byIndex = Config.ActionParamA.GetByIndex(0);
			int byIndex2 = Config.ActionParamA.GetByIndex(1);
			float num = (float)Config.ActionParamA.GetByIndex(2) * 0.001f;
			float duration = (float)Config.ActionParamA.GetByIndex(3) * 0.001f;
			float num2 = (float)Config.ActionParamA.GetByIndex(4) * 0.001f;
			bool stopOnGroundHit = Config.ActionParamA.GetByIndex(5) == 1;
			int byIndex3 = Config.ActionParamC.GetByIndex(0, 1);
			float3 realDirection = GetRealDirection(world, targetEntityId, casterEntityId, byIndex2, byIndex3, Config);
			realDirection = math.normalizesafe(realDirection);
			realDirection *= num;
			if (GetMoveConfig(byIndex) is AdditiveCustomVelocityMoveConfig { customVelocity: var customVelocity } additiveCustomVelocityMoveConfig)
			{
				customVelocity.customVelocity = realDirection;
				customVelocity.duration = duration;
				customVelocity.useOverrideGravity = num2 > 0f;
				customVelocity.overrideGravity = num2 * float3.up * -1f;
				customVelocity.stopOnGroundHit = stopOnGroundHit;
				MoveUtil.ChangeMoveState(OwnerWorld, OwnerWorld.GetEntity(targetEntityId), casterEntityId, additiveCustomVelocityMoveConfig);
			}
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
			return math.cross(float6, float5) * num + float6 * num2 + float5 * num3;
		}
		return float5;
	}

	private MovementConfigBase? GetMoveConfig(int moveConfigId)
	{
		return MoveUtil.GetMoveConfigById(OwnerWorld, moveConfigId);
	}
}
