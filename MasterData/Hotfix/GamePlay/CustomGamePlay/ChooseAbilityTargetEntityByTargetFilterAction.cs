using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ChooseAbilityTargetEntityByTargetFilter)]
public class ChooseAbilityTargetEntityByTargetFilterAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		Entity entity = OwnerWorld.GetEntity(entityId);
		if (entity == null)
		{
			return;
		}
		if (OwnerWorld.IsRunningClient())
		{
			if (!entity.IsAutonomousEntity(OwnerWorld))
			{
				return;
			}
		}
		else if (!PawnUtil.IsBot(entity))
		{
			return;
		}
		PlayerAimViewComponent playerAimViewComponent = entity.Get<PlayerAimViewComponent>();
		if (playerAimViewComponent == null)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		if (byIndex == 0)
		{
			return;
		}
		float num = (float)Config.ActionParamB.GetByIndex(0) * 0.001f;
		float num2 = (float)Config.ActionParamC.GetByIndex(0) * 0.001f;
		TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, entityId, entityId);
		if (num > 0.01f)
		{
			targetFilterContext.CustomRadius(num);
		}
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
		if (list.Count > 0 && list[0] != null)
		{
			playerAimViewComponent.AbilityTargetEntityId = list[0].ID;
		}
		else
		{
			bool flag = false;
			if (num2 > 0.01f && playerAimViewComponent.AbilityTargetEntityId != 0)
			{
				Entity entity2 = OwnerWorld.GetEntity(playerAimViewComponent.AbilityTargetEntityId);
				CombatActor combatActor = ((entity2 == null) ? null : entity2.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
				CombatActor combatActor2 = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
				if (combatActor != null && combatActor2 != null && math.distance(combatActor.GetLogicPos(), combatActor2.GetLogicPos()) <= num2)
				{
					flag = true;
				}
			}
			if (flag)
			{
				playerAimViewComponent.AbilityTargetEntityId = playerAimViewComponent.AbilityTargetEntityId;
			}
			else
			{
				playerAimViewComponent.AbilityTargetEntityId = 0u;
			}
		}
		playerAimViewComponent.AbilityReportCommandFrame = OwnerWorld.CommandFrame;
		CollectionPool<List<Entity>, Entity>.Release(list);
	}
}
