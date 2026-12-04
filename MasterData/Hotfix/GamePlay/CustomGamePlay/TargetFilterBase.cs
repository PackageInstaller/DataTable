using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public abstract class TargetFilterBase : ITargetFilter, IResetable
{
	public List<Entity> ResultList = new List<Entity>();

	private GamePlayTagContainerCfg TagFilter;

	private EGamePlayTagMatchType tagMatchType;

	private int FiterNum;

	protected const int DEFAULT_COARSE_FILTER_COUNT = 10;

	protected const int MAX_COARSE_FILTER_COUNT = 100;

	protected int CoarseFilterCount = 10;

	private int SortConditionGroupId;

	private int SortType;

	private int ConditionGroupId;

	protected int ConfigId;

	protected bool IsIgnoreTurret;

	protected bool IsCheckBlock;

	private static Comparison<TargetFilterSortEntityParam> SortComparison = (TargetFilterSortEntityParam a, TargetFilterSortEntityParam b) =>
	{
		if (a.isPassCondition && !b.isPassCondition)
		{
			return -1;
		}
		return (!a.isPassCondition && b.isPassCondition) ? 1 : a.priority.CompareTo(b.priority);
	};

	public virtual void Init(World world, TargetFilterConfig filterConfig)
	{
		TagFilter = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		TagFilter.AddTagListToContainer(world, filterConfig.FilterGamePlayTags);
		tagMatchType = (EGamePlayTagMatchType)filterConfig.FilterGamePlayTagsType;
		IsIgnoreTurret = filterConfig.IgnoreTurret > 0;
		FiterNum = ((filterConfig.FiterNum > 0) ? filterConfig.FiterNum : 10);
		SortConditionGroupId = filterConfig.SortParamList.GetByIndex(0);
		SortType = filterConfig.SortParamList.GetByIndex(1);
		ConditionGroupId = filterConfig.ConditionGroupId;
		ConfigId = filterConfig.Id;
		IsCheckBlock = false;
		CoarseFilterCount = math.min(FiterNum + 10, 100);
	}

	protected abstract void OnFilterTarget(World world, TargetFilterContext context);

	public List<Entity> FilterTarget(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		OnFilterTarget(world, context);
		PostFilterTarget(world, in context);
		Pick(world, context);
		return ResultList;
	}

	protected abstract void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context);

	protected abstract void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context);

	public List<Entity> FilterTargetFromList(World world, List<Entity> list, TargetFilterContext context)
	{
		ResultList.Clear();
		OnFilterTargetFromList(world, list, context);
		PostFilterTarget(world, in context);
		Pick(world, context);
		return ResultList;
	}

	private void PostFilterTarget(World world, in TargetFilterContext context)
	{
		if (ResultList.Count == 0 || !IsNeedPostCheck())
		{
			return;
		}
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			Entity entity = ResultList[num];
			if (!OnPostCheck(world, entity, in context))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	private bool IsNeedPostCheck()
	{
		if (TagFilter.Count <= 0 && !IsIgnoreTurret && ConditionGroupId <= 0)
		{
			return IsCheckBlock;
		}
		return true;
	}

	private bool OnPostCheck(World world, Entity entity, in TargetFilterContext context)
	{
		if (entity == null)
		{
			return false;
		}
		if (TagFilter.Count > 0 && !GamePlayStaticUtils.HasTagByMatchType(world, entity.ID, TagFilter, tagMatchType))
		{
			return false;
		}
		if (IsIgnoreTurret && entity.HasTag(1018))
		{
			return false;
		}
		if (ConditionGroupId > 0)
		{
			ConditionCheckContext context2 = new ConditionCheckContext
			{
				SelfId = context.ConditionEntityID,
				OpponentId = entity.ID,
				CasterId = context.ConditionEntityID,
				HintId = ConfigId,
				Source = EConditionCheckSource.TargetFilter
			};
			if (!ConditionUtil.CheckCondition(world, ConditionGroupId, context2))
			{
				return false;
			}
		}
		if (IsCheckBlock && CheckEntityIsBlockByObstacle(world, entity, context.ColliderBindParamsExtend.StartCheckPosition, TeamUtils.GetTeamGroupId(world, context.ConditionEntityID)))
		{
			return false;
		}
		return true;
	}

	private void Pick(World world, TargetFilterContext context)
	{
		if (SortType == 0 && SortConditionGroupId == 0)
		{
			SimpleSuffle(ref ResultList, FiterNum);
		}
		else if (SortType == 3)
		{
			if (ResultList.Count > FiterNum)
			{
				ResultList.RemoveRange(FiterNum, ResultList.Count - FiterNum);
			}
		}
		else
		{
			PickBySort(world, ConfigId, ref ResultList, FiterNum, context.StartEntityPos, SortConditionGroupId, SortType);
		}
	}

	public abstract void OnReset();

	public void ClearResultList()
	{
		ResultList.Clear();
	}

	public void Reset()
	{
		OnReset();
		CommonObjectPool.Instance().RecycleToPool(ref TagFilter);
		ResultList.Clear();
		tagMatchType = EGamePlayTagMatchType.HasAny;
		FiterNum = 0;
		SortType = 0;
		ConditionGroupId = 0;
		ConfigId = 0;
		SortConditionGroupId = 0;
		IsIgnoreTurret = false;
		CoarseFilterCount = 10;
		IsCheckBlock = false;
	}

	private static void SimpleSuffle(ref List<Entity> list, int count)
	{
		if (count > list.Count)
		{
			count = list.Count;
		}
		for (int i = 0; i < count; i++)
		{
			int num = RandomUtil.worldRandomInt(i, list.Count);
			List<Entity> list2 = list;
			int index = i;
			List<Entity> obj = list;
			int index2 = num;
			Entity value = list[num];
			Entity value2 = list[i];
			list2[index] = value;
			obj[index2] = value2;
		}
		list.RemoveRange(count, list.Count - count);
	}

	private static void PickBySort(World world, int ConfigId, ref List<Entity> list, int count, float3 startPos, int sortConditionGroupId, int sortType)
	{
		if (count > list.Count)
		{
			count = list.Count;
		}
		List<TargetFilterSortEntityParam> list2 = CollectionPool<List<TargetFilterSortEntityParam>, TargetFilterSortEntityParam>.Get();
		for (int i = 0; i < list.Count; i++)
		{
			Entity entity = list[i];
			float priority = 0f;
			bool isPassCondition = true;
			if (sortConditionGroupId != 0)
			{
				ConditionCheckContext context = new ConditionCheckContext
				{
					SelfId = entity.ID,
					OpponentId = entity.ID,
					CasterId = entity.ID,
					HintId = ConfigId,
					Source = EConditionCheckSource.TargetFilter
				};
				isPassCondition = ConditionUtil.CheckCondition(world, sortConditionGroupId, context);
			}
			switch (sortType)
			{
			case 1:
				if (entity.GetComponent<BaseCombatActorComponent, Game>() != null && entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor != null)
				{
					priority = math.distancesq(entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos(), startPos);
				}
				break;
			case 2:
				if (entity.GetComponent<BaseCombatActorComponent, Game>() != null && entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor != null)
				{
					float3 logicPos = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
					priority = -1f * math.distancesq(logicPos, startPos);
				}
				break;
			default:
				priority = RandomUtil.worldRandomFloat(0f, 1f);
				break;
			}
			list2.Add(new TargetFilterSortEntityParam(entity, isPassCondition, priority));
		}
		list2.Sort(SortComparison);
		list.Clear();
		for (int j = 0; j < count; j++)
		{
			list.Add(list2[j].entity);
		}
		CollectionPool<List<TargetFilterSortEntityParam>, TargetFilterSortEntityParam>.Release(list2);
	}

	protected bool CheckEntityIsBlockByObstacle(World world, Entity? checkEntity, float3 startPosition, uint eteam)
	{
		if (checkEntity == null)
		{
			return true;
		}
		CombatActor combatActor = checkEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
		if (combatActor == null)
		{
			return true;
		}
		float3 logicPos = combatActor.GetLogicPos();
		float num = (checkEntity.GetEntityActor<IEntityActor>() as IColliderDetail)?.GetHeight() ?? 0.4f;
		logicPos += new float3(0f, num / 2f, 0f);
		float3 float5 = math.normalize(logicPos - startPosition);
		ImpactInfo impactInfo = new ImpactInfo();
		for (int i = 0; i < 5; i++)
		{
			if (world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, startPosition, logicPos, PhysicsLayerDefine.GetAoeObstacleFlag((ETeam)eteam), ref impactInfo))
			{
				if ((uint)impactInfo.HitEntityId == 0)
				{
					return true;
				}
				if ((uint)impactInfo.HitEntityId == checkEntity.ID)
				{
					return false;
				}
				if (AoeUtils.CheckEntityBlockAoeCheck(world, world.GetEntity(impactInfo.HitEntityId)))
				{
					return true;
				}
				startPosition = impactInfo.HitLocation + float5 * 0.05f;
			}
		}
		return false;
	}
}
