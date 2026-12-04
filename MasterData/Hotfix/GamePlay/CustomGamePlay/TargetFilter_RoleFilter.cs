using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.RoleFilter)]
public class TargetFilter_RoleFilter : TargetFilterBase
{
	public int ChoseType;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		ChoseType = ((filterConfig.ParamA.Count > 0) ? filterConfig.ParamA[0] : 0);
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		IMatcher matcher = Matcher.AnyOfTags(1001);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		OnFilterTargetFromList(world, entities, context);
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		ResultList.Clear();
		foreach (Entity entity in entities)
		{
			if (entity.HasTag(1001))
			{
				if (ChoseType == 0 && entity.HasTag(46))
				{
					ResultList.Add(entity);
				}
				else if (ChoseType == 1 && !entity.HasTag(46))
				{
					ResultList.Add(entity);
				}
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		ResultList.Clear();
		foreach (Entity entity in entities)
		{
			if (entity.HasTag(1001))
			{
				if (ChoseType == 0 && entity.HasTag(46))
				{
					ResultList.Add(entity);
				}
				else if (ChoseType == 1 && !entity.HasTag(46))
				{
					ResultList.Add(entity);
				}
			}
		}
	}

	public override void OnReset()
	{
	}
}
