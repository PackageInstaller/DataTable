#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class PointDistributionFactory : IResetable
{
	protected PointDistributionDataCircle CircleData;

	protected PointDistributionDataRectangle RectangleData;

	protected PointDistributionDataSector SectorData;

	protected PointDistributionDataCone ConeData;

	protected PointDistributionDataBuilderCircle CircleBuilder;

	protected PointDistributionDataBuilderRectangle RectangleBuilder;

	protected PointDistributionDataBuilderSector SectorBuilder;

	protected PointDistributionDataBuilderCone ConeBuilder;

	public PointDistributionFactory()
	{
		CircleData = new PointDistributionDataCircle();
		RectangleData = new PointDistributionDataRectangle();
		SectorData = new PointDistributionDataSector();
		ConeData = new PointDistributionDataCone();
		CircleBuilder = new PointDistributionDataBuilderCircle();
		RectangleBuilder = new PointDistributionDataBuilderRectangle();
		SectorBuilder = new PointDistributionDataBuilderSector();
		ConeBuilder = new PointDistributionDataBuilderCone();
	}

	public static bool GetPoints(World world, uint callEntityId, PointDistributionFactory factory, List<PointWrapper> points, int configIndex, bool bDrawDebug = false, float drawDebugDuration = 2f)
	{
		if (world == null || points == null)
		{
			return false;
		}
		Entity entity = world.GetEntity(callEntityId);
		if (entity == null)
		{
			return false;
		}
		points.Clear();
		PointDistributionConfig pointDistributionConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPointDistributionConfig.Get(configIndex);
		if (pointDistributionConfig == null)
		{
			Log.Error($"[GamePlay][Battle]PointDistribution 无法通过{configIndex} 获取对应配置，请检查索引合法性");
			return false;
		}
		FPointDistributionDataBuildParam buildParam = new FPointDistributionDataBuildParam
		{
			CallEntity = entity,
			CallWorld = world,
			Config = pointDistributionConfig,
			Factory = factory
		};
		PointDistributionGeometryData pointDistributionGeometryData;
		switch (pointDistributionConfig.DistributionType)
		{
		case 1:
			buildParam.Data = factory.CircleData;
			pointDistributionGeometryData = factory.CircleBuilder.Build(ref buildParam);
			break;
		case 2:
			buildParam.Data = factory.RectangleData;
			pointDistributionGeometryData = factory.RectangleBuilder.Build(ref buildParam);
			break;
		case 3:
			buildParam.Data = factory.SectorData;
			pointDistributionGeometryData = factory.SectorBuilder.Build(ref buildParam);
			break;
		case 4:
			buildParam.Data = factory.ConeData;
			pointDistributionGeometryData = factory.ConeBuilder.Build(ref buildParam);
			break;
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution 分布类型:{pointDistributionConfig.DistributionType}填写非法");
			return false;
		}
		List<GeometryPoint> list = CollectionPool<List<GeometryPoint>, GeometryPoint>.Get();
		switch (buildParam.Config.RuleType)
		{
		case 1:
			PointGenerationHandler.GenerateByRowColumn(pointDistributionGeometryData, buildParam.Config.RuleParamA, buildParam.Config.RuleParamB, list);
			break;
		case 2:
			PointGenerationHandler.GenerateAverage(pointDistributionGeometryData, pointDistributionConfig.RuleParamA, list);
			break;
		default:
			Log.Error($"[GamePlay][Battle]PointDistribution 分布规则:{pointDistributionConfig.RuleType}填写非法，或是没有编写对应Case");
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			points.Add(new PointWrapper
			{
				GeometryCenter = pointDistributionGeometryData.Center,
				Relativelocation = list[i].RelativeLocation,
				Direction = pointDistributionGeometryData.CenterForward,
				OptionalCenterTargetEntityId = pointDistributionGeometryData.OptionalCenterEntityId,
				OptionalRow = list[i].OptionalRow,
				OptionalColumn = list[i].OptionalColumn
			});
		}
		if (bDrawDebug)
		{
			IDebugToolService service = buildParam.CallWorld.GetService<IDebugToolService>("DebugToolService");
			if (service != null)
			{
				foreach (PointWrapper point in points)
				{
					service.DrawCircle(point.WorldPosition, point.WorldPosition, 0.1f, DebugColor.kColorGreen, drawDebugDuration);
				}
			}
		}
		list.Clear();
		CollectionPool<List<GeometryPoint>, GeometryPoint>.Release(list);
		return points.Count > 0;
	}

	public void Reset()
	{
		CircleData.Reset();
		RectangleData.Reset();
		SectorData.Reset();
		ConeData.Reset();
	}
}
