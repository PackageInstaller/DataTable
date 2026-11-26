using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Units.World;

internal static class UpdateBucketDefine
{
	internal const float UpdateLodCalculatePercentagePerTick = 0.02f;

	internal const int MaxUpdateLodCalculateCountPerTick = 32;

	internal const int UpdateLodCalculateBucketCapacity = 512;

	internal const EWorldUnitUpdateLodLevel HiZOccludedMinLodLevel = EWorldUnitUpdateLodLevel.DIST_IN_120;

	internal static readonly UnitUpdateBucketConfig UpdateLodCalculateBucketConfig = UnitUpdateBucketConfig.CreateDynamicRoundRobin(0.02f, 32, accumulateDeltaTimePerElement: false);

	internal static readonly IReadOnlyList<WorldUnitUpdateLodDistanceConfig> UpdateLodDistanceConfigs = new List<WorldUnitUpdateLodDistanceConfig>(6)
	{
		new WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel.DIST_IN_15, 15f, 1),
		new WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel.DIST_IN_30, 30f, 2),
		new WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel.DIST_IN_60, 60f, 4),
		new WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel.DIST_IN_120, 120f, 8),
		new WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel.DIST_OUT_120, float.PositiveInfinity, 16),
		new WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel.NO_INSTANCE, float.NaN, 256)
	};

	internal static readonly IReadOnlyList<Type> UnitBucketUpdateOrder = new List<Type>();

	internal static readonly IReadOnlyList<Type> ComponentBucketUpdateOrder = new List<Type>();
}
