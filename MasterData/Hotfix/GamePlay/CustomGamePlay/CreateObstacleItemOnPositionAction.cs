#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.CreateObstacleItemOnPosition)]
public class CreateObstacleItemOnPositionAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		int byIndex2 = Config.ActionParamA.GetByIndex(1, 1);
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex3 = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex3, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					SpawnObstacle(byIndex, byIndex2, list[i], entityId, Config, in executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			Entity entity = OwnerWorld.GetEntity(num);
			if (entity != null)
			{
				SpawnObstacle(byIndex, byIndex2, entity, entityId, Config, in executeParam);
			}
		}
	}

	private void SpawnObstacle(int ObstacleItemID, int num, Entity targetEntity, uint ownEntityId, SkillActionConfig Config, in FSkillActionExecuteParam executeParam)
	{
		int byIndex = Config.ActionParamC.GetByIndex(0);
		int byIndex2 = Config.ActionParamC.GetByIndex(1);
		switch (byIndex)
		{
		case 1:
		{
			if (executeParam.SkillActionExecuteWay != ESkillActionExecuteWay.Ability)
			{
				Log.Error($"[CreateObstacleItemOnPositionAction] this action id:{Config.Id}  type == 1 should only be raised by ability, source:{executeParam.SkillActionExecuteWay} {executeParam.BDSource}");
				break;
			}
			PlayerAimViewComponent component2 = targetEntity.GetComponent<PlayerAimViewComponent, Game>();
			if (component2 != null)
			{
				float3 abilityTargetPosition = component2.AbilityTargetPosition;
				quaternion rot = quaternion.Euler(math.radians(component2.AbilityTargetRotation));
				RealCreateObstacleItem(ownEntityId, ObstacleItemID, num, abilityTargetPosition, rot, in executeParam);
			}
			break;
		}
		case 0:
		{
			BaseCombatActorComponent component = targetEntity.GetComponent<BaseCombatActorComponent>();
			float3 logicPos = component.BaseCombatActor.GetLogicPos();
			float num2 = (float)Config.ActionParamC.GetByIndex(2) * 0.001f;
			float num3 = (float)Config.ActionParamC.GetByIndex(3) * 0.001f;
			float num4 = (float)Config.ActionParamC.GetByIndex(4) * 0.001f;
			switch (byIndex2)
			{
			case 0:
			{
				float num5 = 0f;
				float num6 = 360f / (float)num;
				float3 float6 = component.BaseCombatActor.GetLogicRotation().ToEular();
				for (int i = 0; i < num; i++)
				{
					quaternion quaternion3 = quaternion.Euler(new float3(0f, float6.y + math.radians(num5), 0f));
					float3 float7 = math.mul(quaternion3, float3.forward);
					float3 spawnPosition = logicPos + math.cross(float3.up, float7) * num2 + float3.up * num3 + float7 * num4;
					ObstacleItemParams obstacleItemParams = new ObstacleItemParams
					{
						ObstacleItemId = ObstacleItemID,
						CasterId = ownEntityId,
						OwnerId = ownEntityId
					};
					obstacleItemParams.spawnPosition = spawnPosition;
					obstacleItemParams.spawnRotation = quaternion3;
					ObstacleItemUtils.SpawnObstacleItem(OwnerWorld, obstacleItemParams);
					num5 += num6;
				}
				break;
			}
			case 1:
			case 2:
			{
				quaternion quaternion2 = quaternion.identity;
				if (component != null && component.BaseCombatActor != null)
				{
					quaternion2 = component.BaseCombatActor.GetLogicRotation();
					quaternion2 = quaternion.Euler(new float3(0f, quaternion2.ToEular().y + ((byIndex2 == 2) ? math.radians(180f) : 0f), 0f));
				}
				float3 float5 = math.mul(quaternion2, float3.forward);
				logicPos = logicPos + math.cross(float3.up, float5) * num2 + float3.up * num3 + float5 * num4;
				RealCreateObstacleItem(ownEntityId, ObstacleItemID, num, logicPos, quaternion2, in executeParam);
				break;
			}
			}
			break;
		}
		}
	}

	private void RealCreateObstacleItem(uint ownEntityId, int ObstacleItemID, int num, float3 pos, quaternion rot, in FSkillActionExecuteParam executeParam)
	{
		for (int i = 0; i < num; i++)
		{
			ObstacleItemParams obstacleItemParams = new ObstacleItemParams
			{
				ObstacleItemId = ObstacleItemID,
				CasterId = ownEntityId,
				OwnerId = ownEntityId,
				RankFactorThousand = executeParam.RankFactor.RankFactorThousand
			};
			obstacleItemParams.spawnPosition = pos;
			obstacleItemParams.spawnRotation = rot;
			ObstacleItemUtils.SpawnObstacleItem(OwnerWorld, obstacleItemParams);
		}
	}
}
