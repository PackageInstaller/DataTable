using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.EntityTag)]
public class TargetFilter_EntityTag : TargetFilterBase
{
	public List<int> EntityTag = new List<int>();

	public int TagConditionType;

	public bool IgnoreStartEntity;

	public bool IgnoreConditionEntity;

	private IMatcher matcher;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		EntityTag = filterConfig.ParamA;
		TagConditionType = ((filterConfig.ParamB.Count > 0) ? filterConfig.ParamB[0] : 0);
		IgnoreStartEntity = ((filterConfig.ParamD.Count > 0 && filterConfig.ParamD[0] == 1) ? true : false);
		IgnoreConditionEntity = ((filterConfig.ParamD.Count > 1 && filterConfig.ParamD[1] == 1) ? true : false);
		matcher = Matcher.AnyOfTags(EntityTag.ToArray());
		if (TagConditionType == 1)
		{
			matcher = Matcher.AllOfTags(EntityTag.ToArray());
		}
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		OnFilterTargetFromList(world, entities, context);
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		ResultList.Clear();
		foreach (Entity entity in entities)
		{
			if (OnFilterTarget(entity, context))
			{
				break;
			}
		}
		if (ResultList.Count > CoarseFilterCount)
		{
			ResultList.RemoveRange(CoarseFilterCount, ResultList.Count - CoarseFilterCount);
		}
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		ResultList.Clear();
		foreach (Entity entity in entities)
		{
			if (OnFilterTarget(entity, context))
			{
				break;
			}
		}
		if (ResultList.Count > CoarseFilterCount)
		{
			ResultList.RemoveRange(CoarseFilterCount, ResultList.Count - CoarseFilterCount);
		}
	}

	protected bool OnFilterTarget(Entity entity, TargetFilterContext context)
	{
		if (!entity.CheckTags((EGamePlayTagMatchType)TagConditionType, EntityTag))
		{
			return false;
		}
		if (IgnoreStartEntity && entity.ID == context.StartEntityID)
		{
			return false;
		}
		if (IgnoreConditionEntity && entity.ID == context.ConditionEntityID)
		{
			return false;
		}
		ResultList.Add(entity);
		if (ResultList.Count >= CoarseFilterCount)
		{
			return true;
		}
		return false;
	}

	public override void OnReset()
	{
		EntityTag.Clear();
		TagConditionType = 0;
		matcher = null;
		IgnoreStartEntity = false;
		IgnoreConditionEntity = false;
	}
}
