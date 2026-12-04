#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.ClientScreenDisk)]
public class TargetFilter_ScreenDisk : TargetFilterBase
{
	private IMatcher entityMatcher;

	private int shapeType;

	private float diameterRatio;

	private float maxDistance;

	public bool IgnoreStartEntity;

	public bool IgnoreConditionEntity;

	public int ServerTargetFilterId;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		shapeType = filterConfig.ParamA.GetByIndex(0);
		diameterRatio = (float)filterConfig.ParamB.GetByIndex(0) * 0.001f;
		maxDistance = (float)filterConfig.ParamB.GetByIndex(1) * 0.001f;
		ServerTargetFilterId = filterConfig.ParamE.GetByIndex(0);
		entityMatcher = Matcher.AnyOfTags(filterConfig.ParamC.ToArray());
		IgnoreStartEntity = filterConfig.ParamD.GetByIndex(0) > 0;
		IgnoreConditionEntity = filterConfig.ParamD.GetByIndex(1) > 0;
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		if (world.IsRunningClient())
		{
			OnFilterTarget_Client(world, context);
		}
		else
		{
			OnFilterTarget_Server(world, context);
		}
	}

	private void OnFilterTarget_Client(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (service == null)
		{
			return;
		}
		float overrideRadius = diameterRatio;
		if (context.IsOverrideRadius)
		{
			overrideRadius = context.OverrideRadius;
		}
		if (shapeType == 0)
		{
			service.ScreenDiskDetect(world, overrideRadius, maxDistance, entityMatcher, ref ResultList);
		}
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			Entity entity = ResultList[num];
			if (IgnoreStartEntity && entity.ID == context.StartEntityID)
			{
				ResultList.RemoveAt(num);
			}
			else if (IgnoreConditionEntity && entity.ID == context.ConditionEntityID)
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	private void OnFilterTarget_Server(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		if (ServerTargetFilterId != 0)
		{
			TargetFilterUtils.GetEntityWithFilterPrefab(world, ServerTargetFilterId, context, ResultList);
		}
		else
		{
			Log.Error($"[TargetFilter_ScreenDisk] ServerTargetFilterId is 0, 需要为{ConfigId}的筛选器配置一个server使用的替代品.");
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
		shapeType = 0;
		diameterRatio = 0f;
		maxDistance = 0f;
		entityMatcher = null;
		IgnoreStartEntity = false;
		IgnoreConditionEntity = false;
		ServerTargetFilterId = 0;
	}
}
