#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.ColliderBindBase)]
public class TargetFilter_ColliderBindBase : TargetFilterBase
{
	public List<PhysicTraceType> PhysicTraceTypes;

	public IPhysicsService mPhysicsService;

	protected World mWorld;

	private int TraceFlagResult;

	private int LayerMaskConfig;

	public int GetTraceFlagResults
	{
		get
		{
			TraceFlagResult = 0;
			if (PhysicTraceTypes == null)
			{
				Log.Error($"[TargetFilter_ColliderBindBase]: {ConfigId} 请检查配置 LayerMaskConfig：{LayerMaskConfig}");
				return TraceFlagResult;
			}
			PhysicsLayerDefine.AddTraceFlagTypeValues(ref TraceFlagResult, PhysicTraceTypes);
			return TraceFlagResult;
		}
	}

	public virtual void InitColliderInfos(World world)
	{
		mWorld = world;
		mPhysicsService = mWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
	}

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		InitColliderInfos(world);
	}

	protected void CollectHitEntities(World world, List<ImpactInfo> impactInfoList, ref List<Entity> resultList)
	{
		for (int i = 0; i < impactInfoList.Count; i++)
		{
			if ((uint)impactInfoList[i].HitEntityId != 0)
			{
				Entity entity = world.GetEntity(impactInfoList[i].HitEntityId);
				if (entity != null && !resultList.Contains(entity))
				{
					resultList.Add(entity);
				}
			}
		}
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
	}

	public override void OnReset()
	{
	}
}
