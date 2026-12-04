#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.Composite)]
public class TargetFilter_Composite : TargetFilterBase
{
	public List<ITargetFilter> AllFilters = new List<ITargetFilter>();

	public int ConditionType;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		ConditionType = ((filterConfig.ParamB.Count > 0) ? filterConfig.ParamB[0] : 0);
		AllFilters.Clear();
		List<int> paramA = filterConfig.ParamA;
		for (int i = 0; i < paramA.Count; i++)
		{
			if (TargetFilterUtils.TargetFilterPrefab.ContainsKey(paramA[i]))
			{
				AllFilters.Add(TargetFilterUtils.TargetFilterPrefab[paramA[i]]);
			}
			else
			{
				Log.Error($"[TargetFilter] {ConfigId} CompositeFilter error,Dic dont have ID:" + paramA[i]);
			}
		}
	}

	private void HandleListUnion(List<Entity> resultEntityList, List<Entity> sourceEntityList)
	{
		for (int i = 0; i < sourceEntityList.Count; i++)
		{
			if (!resultEntityList.Contains(sourceEntityList[i]))
			{
				resultEntityList.Add(sourceEntityList[i]);
			}
		}
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		if (ConditionType == 0)
		{
			FilterUnion(world, context);
		}
		else
		{
			FilterIntersection(world, context);
		}
	}

	private void FilterUnion(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		for (int i = 0; i < AllFilters.Count; i++)
		{
			List<Entity> list = AllFilters[i].FilterTarget(world, context);
			if (i != 0)
			{
				HandleListUnion(ResultList, list);
			}
			else
			{
				for (int j = 0; j < list.Count; j++)
				{
					ResultList.Add(list[j]);
				}
			}
			if (ConditionType == 0 && ResultList.Count >= CoarseFilterCount)
			{
				break;
			}
		}
		if (ResultList.Count > CoarseFilterCount)
		{
			ResultList.RemoveRange(CoarseFilterCount, ResultList.Count - CoarseFilterCount);
		}
	}

	private void FilterIntersection(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		for (int i = 0; i < AllFilters.Count; i++)
		{
			if (i != 0)
			{
				List<Entity> collection = AllFilters[i].FilterTargetFromList(world, ResultList, context);
				ResultList.Clear();
				ResultList.AddRange(collection);
				continue;
			}
			List<Entity> list = AllFilters[i].FilterTarget(world, context);
			for (int j = 0; j < list.Count; j++)
			{
				ResultList.Add(list[j]);
			}
		}
		if (ResultList.Count > CoarseFilterCount)
		{
			ResultList.RemoveRange(CoarseFilterCount, ResultList.Count - CoarseFilterCount);
		}
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		Log.Error($" {ConfigId} TargetFilter_Composite invoke TargetFilter_Composite, WRONG!!");
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
	}

	public override void OnReset()
	{
		ResultList.Clear();
		AllFilters.Clear();
	}
}
