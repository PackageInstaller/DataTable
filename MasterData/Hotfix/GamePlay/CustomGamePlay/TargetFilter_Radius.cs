using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.RadiusFilter)]
public class TargetFilter_Radius : TargetFilterBase
{
	public List<int> EntityTag = new List<int>();

	public float Radius;

	public int TagConditionType;

	public bool IgnoreStartEntity;

	public bool IgnoreConditionEntity;

	public float Xbias;

	public float Zbias;

	public TargetFilterConfig? Config;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		EntityTag = filterConfig.ParamA;
		TagConditionType = ((filterConfig.ParamB.Count > 0) ? filterConfig.ParamB[0] : 0);
		Radius = ((filterConfig.ParamC.Count > 0) ? ((float)filterConfig.ParamC[0] * 0.001f) : 0f);
		IgnoreStartEntity = ((filterConfig.ParamD.Count > 0 && filterConfig.ParamD[0] == 1) ? true : false);
		IgnoreConditionEntity = ((filterConfig.ParamD.Count > 1 && filterConfig.ParamD[1] == 1) ? true : false);
		Xbias = ((filterConfig.ParamE.Count > 0) ? ((float)filterConfig.ParamE[0] * 0.001f) : 0f);
		Zbias = ((filterConfig.ParamE.Count > 1) ? ((float)filterConfig.ParamE[1] * 0.001f) : 0f);
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		IMatcher matcher = Matcher.AnyOfTags(EntityTag.ToArray());
		if (TagConditionType == 1)
		{
			matcher = Matcher.AllOfTags(EntityTag.ToArray());
		}
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		OnFilterTargetFromList(world, entities, context);
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		ResultList.Clear();
		float realRadius = CalculateRealRadius(world, context);
		Entity entity = world.GetEntity(context.StartEntityID);
		if (entity == null)
		{
			return;
		}
		float3 startPoint = CalculateStartPoint(context);
		for (int i = 0; i < entities.Count; i++)
		{
			Entity curEntity = entities[i];
			ProcessEntity(world, curEntity, entity, context, startPoint, realRadius);
			if (ResultList.Count >= CoarseFilterCount)
			{
				break;
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		ResultList.Clear();
		float realRadius = CalculateRealRadius(world, context);
		Entity entity = world.GetEntity(context.StartEntityID);
		if (entity == null)
		{
			return;
		}
		float3 startPoint = CalculateStartPoint(context);
		foreach (Entity curEntity in entities)
		{
			ProcessEntity(world, curEntity, entity, context, startPoint, realRadius);
			if (ResultList.Count >= CoarseFilterCount)
			{
				break;
			}
		}
	}

	private void ProcessEntity(World world, Entity curEntity, Entity StartEntity, TargetFilterContext context, float3 startPoint, float realRadius)
	{
		if (ShouldProcessEntity(curEntity, StartEntity, context) && math.distance(curEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos(), startPoint) <= realRadius)
		{
			ResultList.Add(curEntity);
		}
	}

	private float CalculateRealRadius(World world, TargetFilterContext context)
	{
		float num = Radius;
		if (context.IsOverrideRadius)
		{
			num = context.OverrideRadius;
		}
		if (Config != null)
		{
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.AddTagListToContainer(world, Config.GamePlayTags);
			num = GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.RadiusFilterRadiusCoe, num, context.ConditionEntityID, obj);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		return num;
	}

	private float3 CalculateStartPoint(TargetFilterContext context)
	{
		float3 startEntityPos = context.StartEntityPos;
		if (Xbias != 0f || Zbias != 0f)
		{
			startEntityPos += GetBias(context.ColliderBindParamsExtend.StartCheckDirNormal, Xbias, Zbias);
		}
		return startEntityPos;
	}

	private bool ShouldProcessEntity(Entity curEntity, Entity StartEntity, TargetFilterContext context)
	{
		if (!curEntity.CheckTags((EGamePlayTagMatchType)TagConditionType, EntityTag))
		{
			return false;
		}
		if (StartEntity.GetComponent<BaseCombatActorComponent, Game>() == null || StartEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor == null)
		{
			return false;
		}
		if (IgnoreStartEntity && curEntity.ID == context.StartEntityID)
		{
			return false;
		}
		if (IgnoreConditionEntity && curEntity.ID == context.ConditionEntityID)
		{
			return false;
		}
		return true;
	}

	private static float3 GetBias(float3 forward, float Xbias, float Zbias)
	{
		forward.y = 0f;
		if (forward.Equals(float3.zero))
		{
			forward = float3.forward;
		}
		forward = math.normalize(forward);
		float3 float5 = math.normalize(math.cross(float3.up, forward));
		return Xbias * float5 + Zbias * forward;
	}

	public override void OnReset()
	{
		EntityTag.Clear();
		Radius = 0f;
		TagConditionType = 0;
	}
}
