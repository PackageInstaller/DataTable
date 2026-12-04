using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public struct FPointDistributionDataBuildParam
{
	public World CallWorld;

	public Entity CallEntity;

	public PointDistributionConfig Config;

	public PointDistributionGeometryData Data;

	public PointDistributionFactory Factory;
}
