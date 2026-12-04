using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.DestroyAoe)]
public class DestroyAoeSkillAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		_ = OwnerWorld;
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
					RealDestroyAoe(OwnerWorld, list[i].ID, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealDestroyAoe(OwnerWorld, num, Config);
		}
	}

	private void RealDestroyAoe(World world, uint ownerEntityId, SkillActionConfig Config)
	{
		bool flag = Config.ActionParamC.GetByIndex(0) == 1;
		GamePlayTagContainerCfg obj = null;
		if (flag)
		{
			obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.AddTagListToContainer(world, Config.ActionParamA);
		}
		List<int> actionParamA = Config.ActionParamA;
		IMatcher matcher = Matcher.AnyOfTags(1005);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		AllAoeDataComponent singletonComponent = world.GetSingletonComponent<AllAoeDataComponent>();
		foreach (Entity entity in entities)
		{
			if (!(entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorAoe combatActorAoe))
			{
				continue;
			}
			AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
			AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(entity.ID);
			if (aoeDataInfoWithEntity.OwnerId != ownerEntityId)
			{
				continue;
			}
			if (Config.ActionParamA.Count == 0)
			{
				combatActorAoe.DestroyAoeImmediately();
				continue;
			}
			if (!flag)
			{
				if (actionParamA.Contains(aoeModelInfoWithEntity.AoeId))
				{
					combatActorAoe.DestroyAoeImmediately();
				}
				continue;
			}
			GamePlayTagContainerCfg gamePlayTagContainerCfg = new GamePlayTagContainerCfg();
			gamePlayTagContainerCfg.AddTagListToContainer(world, aoeModelInfoWithEntity.AoeTags);
			if (gamePlayTagContainerCfg.HasTagByMatchType(matchType: (EGamePlayTagMatchType)Config.ActionParamC.GetByIndex(1), world: world, matchContainer: obj))
			{
				combatActorAoe.DestroyAoeImmediately();
			}
		}
		if (flag)
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
	}
}
