using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.SelfFilter)]
public class TargetFilter_SelfFilter : TargetFilterBase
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
		Entity entity = world.GetEntity(context.StartEntityID);
		Entity entity2 = world.GetEntity(context.ConditionEntityID);
		if (ChoseType == 0)
		{
			if (entity != null)
			{
				ResultList.Add(entity);
			}
		}
		else if (ChoseType == 1)
		{
			if (entity2 != null)
			{
				ResultList.Add(entity2);
			}
		}
		else if (ChoseType == 2)
		{
			if (entity != null)
			{
				ResultList.Add(entity);
			}
			if (entity2 != null)
			{
				ResultList.Add(entity2);
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		OnFilterTarget(world, context);
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			if (!entities.Contains(ResultList[num]))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		OnFilterTarget(world, context);
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			if (!Enumerable.Contains(entities, ResultList[num]))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	public override void OnReset()
	{
	}
}
