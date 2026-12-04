using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class PointDistributionUtils
{
	public static bool GetPoints(World world, uint callEntityId, List<PointWrapper> points, int configIndex, bool bDrawDebug = false, float drawDebugDuration = 2f)
	{
		PointDistributionFactory obj = CommonObjectPool.Instance().GetOneObject<PointDistributionFactory>();
		bool points2 = PointDistributionFactory.GetPoints(world, callEntityId, obj, points, configIndex, bDrawDebug, drawDebugDuration);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		return points2;
	}

	public static bool GetRandomPoint(World world, uint callEntityId, int configId, out PointWrapper outPoint, bool bDrawDebug = false, float drawDebugDuration = 2f)
	{
		List<PointWrapper> list = CollectionPool<List<PointWrapper>, PointWrapper>.Get();
		outPoint = default;
		bool flag = false;
		if (GetPoints(world, callEntityId, list, configId, bDrawDebug, drawDebugDuration))
		{
			int index = RandomUtil.worldRandomInt(0, list.Count);
			outPoint = list[index];
			flag = true;
			if (bDrawDebug)
			{
				world.GetService<IDebugToolService>("DebugToolService")?.DrawCircle(outPoint.WorldPosition, outPoint.WorldPosition, 0.15f, DebugColor.kColorRed, drawDebugDuration);
			}
		}
		else
		{
			flag = false;
		}
		list.Clear();
		CollectionPool<List<PointWrapper>, PointWrapper>.Release(list);
		return flag;
	}

	public static bool GetPostProcessedPoints(World world, uint callEntityId, List<PointWrapper> points, int configId, Func<List<PointWrapper>, int, int, bool>? filter = null, Comparison<PointWrapper>? comparison = null, int arg0 = 0, bool bDrawDebug = false, float drawDebugDuration = 2f)
	{
		List<PointWrapper> list = CollectionPool<List<PointWrapper>, PointWrapper>.Get();
		bool points2 = GetPoints(world, callEntityId, list, configId, bDrawDebug, drawDebugDuration);
		points.Clear();
		if (points2)
		{
			if (filter != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (filter(list, i, arg0))
					{
						points.Add(list[i]);
					}
				}
			}
			else
			{
				points.AddRange(list);
			}
			if (comparison != null)
			{
				points.Sort(comparison);
			}
		}
		list.Clear();
		CollectionPool<List<PointWrapper>, PointWrapper>.Release(list);
		return points2;
	}

	public static bool GetTemplatePoints(World world, uint callEntityId, List<PointWrapper> points, int configId, EPointDistributionSortType sortType, EPointDistributionFilterType filterType, bool isReversalA = false, bool isReversalB = false, int arg0 = 0, bool bDrawDebug = false, float drawDebugDuration = 2f)
	{
		Comparison<PointWrapper> comparison = null;
		switch (sortType)
		{
		case EPointDistributionSortType.Distance:
			comparison = (isReversalA ? new Comparison<PointWrapper>(PointDistributionTemplates.ReverseDistanceComparison) : new Comparison<PointWrapper>(PointDistributionTemplates.DistanceComparison));
			break;
		case EPointDistributionSortType.RowColumn:
			if (isReversalA & isReversalB)
			{
				comparison = PointDistributionTemplates.ReverseRowColumnComparison;
			}
			else if (isReversalA)
			{
				comparison = PointDistributionTemplates.RowReverseColumnComparison;
			}
			else
			{
				comparison = ((!isReversalB) ? new Comparison<PointWrapper>(PointDistributionTemplates.RowColumnComparison) : new Comparison<PointWrapper>(PointDistributionTemplates.RowColumnReverseComparison));
			}
			break;
		case EPointDistributionSortType.ColumnRow:
			if (isReversalA & isReversalB)
			{
				comparison = PointDistributionTemplates.ReverseColumnRowComparison;
			}
			else if (isReversalA)
			{
				comparison = PointDistributionTemplates.ColumnReverseRowComparison;
			}
			else
			{
				comparison = ((!isReversalB) ? new Comparison<PointWrapper>(PointDistributionTemplates.ColumnRowComparison) : new Comparison<PointWrapper>(PointDistributionTemplates.ColumnRowReverseComparison));
			}
			break;
		default:
			comparison = null;
			break;
		case EPointDistributionSortType.None:
			break;
		}
		switch (filterType)
		{
		case EPointDistributionFilterType.First:
			new Func<List<PointWrapper>, int, int, bool>(PointDistributionTemplates.FirstFilter);
			break;
		case EPointDistributionFilterType.Last:
			new Func<List<PointWrapper>, int, int, bool>(PointDistributionTemplates.LastFilter);
			break;
		}
		return GetPostProcessedPoints(world, callEntityId, points, configId, null, comparison, arg0, bDrawDebug, drawDebugDuration);
	}

	public static bool GetPointDistribution(World world, uint ownerId, uint targetId, int targetPointDistributionId, out PointWrapper point, int selectPoint = 0)
	{
		point = default;
		PointDistributionConfig pointDistributionConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPointDistributionConfig.Get(targetPointDistributionId);
		if (pointDistributionConfig == null)
		{
			return false;
		}
		if (pointDistributionConfig.TimeOffsetParam == 0)
		{
			if (selectPoint > 0)
			{
				List<PointWrapper> list = CollectionPool<List<PointWrapper>, PointWrapper>.Get();
				EPointDistributionSortType sortType = (EPointDistributionSortType)pointDistributionConfig.SortType;
				bool templatePoints = GetTemplatePoints(world, ownerId, list, targetPointDistributionId, sortType, EPointDistributionFilterType.None, pointDistributionConfig.SortParamA > 0, pointDistributionConfig.SortParamB > 0);
				if (templatePoints && list.Count > 0)
				{
					point = list[math.clamp(selectPoint - 1, 0, list.Count - 1)];
				}
				CollectionPool<List<PointWrapper>, PointWrapper>.Release(list);
				return templatePoints;
			}
			return GetRandomPoint(world, ownerId, targetPointDistributionId, out point);
		}
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			return false;
		}
		VelocityComponent component = entity.GetComponent<VelocityComponent, Game>();
		TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
		if (component != null && component2 != null)
		{
			float3 desiredVelocity = component.DesiredVelocity;
			desiredVelocity.y = 0f;
			point = new PointWrapper
			{
				GeometryCenter = desiredVelocity * pointDistributionConfig.TimeOffsetParam / 10f + component2.LogicPosition,
				OptionalCenterTargetEntityId = targetId
			};
			return true;
		}
		return false;
	}

	public static float3 GetCurrentTargetPosition(uint targetId, World world, IEntityActor entityActor)
	{
		float3 result = AIUtility.InvalidLocation;
		Entity entity = world.GetEntity(targetId);
		if (entity != null)
		{
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
			if (component != null)
			{
				result = component.LogicPosition;
			}
		}
		return result;
	}
}
