using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.DetectedEnemy)]
public class DetectedEnemyAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		World ownerWorld = OwnerWorld;
		Entity entity = ownerWorld.GetEntity(entityId);
		if (!entity.IsLocalRoleEntity())
		{
			return;
		}
		float duration = (float)Config.ActionParamA.GetByIndex(1) * 0.001f;
		int byIndex = Config.ActionParamA.GetByIndex(0);
		BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent>();
		if (component == null || component.BaseCombatActor == null)
		{
			return;
		}
		float3 logicPos = component.BaseCombatActor.GetLogicPos();
		float3 logicForwardVector = component.BaseCombatActor.GetLogicForwardVector();
		AllDetectedEnemyDataComponent singletonComponent = ownerWorld.GetSingletonComponent<AllDetectedEnemyDataComponent>();
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, entityId, entityId, logicPos, math.normalize(logicForwardVector));
		new ColliderBindFilterParamsExtend();
		int filterId = byIndex;
		TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, filterId, targetFilterContext, list);
		if (list.Count > 0)
		{
			foreach (Entity item in list)
			{
				RoleAvatarInfoComponent component2 = item.GetComponent<RoleAvatarInfoComponent>();
				if (component2 != null)
				{
					Entity entity2 = ownerWorld.GetEntity(component2.PlayerEntityId);
					if (entity2 != null)
					{
						DetectedEnemyDataInfo oneObject = CommonObjectPool.Instance().GetOneObject<DetectedEnemyDataInfo>();
						oneObject.Duration = duration;
						oneObject.CasterId = casterId;
						oneObject.bIsNeedRemove = false;
						oneObject.TimePassed = 0f;
						singletonComponent.AddDetectedEnemyDataInfoWithEntity(entity2.ID, oneObject);
					}
				}
			}
			string byIndex2 = Config.ActionParamE.GetByIndex(0);
			if (!string.IsNullOrEmpty(byIndex2))
			{
				AudioUtil.PostEvent(ownerWorld, entity.ID, byIndex2);
			}
		}
		list?.Clear();
		CollectionPool<List<Entity>, Entity>.Release(list);
	}
}
