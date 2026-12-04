using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.FriendEnemyFilter)]
public class TargetFilter_FriendEnemy : TargetFilterBase
{
	public int FilterType;

	public bool IgnoreStartEntity;

	public bool IgnoreConditionEntity;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		FilterType = ((filterConfig.ParamA.Count > 0) ? filterConfig.ParamA[0] : 0);
		IgnoreStartEntity = ((filterConfig.ParamD.Count > 0 && filterConfig.ParamD[0] == 1) ? true : false);
		IgnoreConditionEntity = ((filterConfig.ParamD.Count > 1 && filterConfig.ParamD[1] == 1) ? true : false);
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		IMatcher matcher = Matcher.AnyOfTags(36);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		OnFilterTargetFromList(world, entities, context);
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		Entity entity = world.GetEntity(context.ConditionEntityID);
		ResultList.Clear();
		foreach (Entity entity2 in entities)
		{
			if (OnFilterTarget(world, entity2, entity, context))
			{
				break;
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		Entity entity = world.GetEntity(context.ConditionEntityID);
		ResultList.Clear();
		if (entity == null)
		{
			return;
		}
		foreach (Entity entity2 in entities)
		{
			if (OnFilterTarget(world, entity2, entity, context))
			{
				break;
			}
		}
	}

	protected bool OnFilterTarget(World world, Entity entity, Entity conditionEntity, TargetFilterContext context)
	{
		if (!entity.HasTag(36))
		{
			return false;
		}
		if (FilterType == 0 && TeamUtils.IsHostile(world, conditionEntity, entity))
		{
			if (TestEntity(entity, context.StartEntityID, context.ConditionEntityID))
			{
				ResultList.Add(entity);
			}
		}
		else if (FilterType == 1 && !TeamUtils.IsHostile(world, conditionEntity, entity) && TestEntity(entity, context.StartEntityID, context.ConditionEntityID))
		{
			ResultList.Add(entity);
		}
		if (ResultList.Count >= CoarseFilterCount)
		{
			return true;
		}
		return false;
	}

	private bool TestEntity(Entity entity, uint StartEntityID, uint ConditionEntityID)
	{
		if (IgnoreStartEntity && entity.ID == StartEntityID)
		{
			return false;
		}
		if (IgnoreConditionEntity && entity.ID == ConditionEntityID)
		{
			return false;
		}
		return true;
	}

	public override void OnReset()
	{
		ResultList.Clear();
	}
}
