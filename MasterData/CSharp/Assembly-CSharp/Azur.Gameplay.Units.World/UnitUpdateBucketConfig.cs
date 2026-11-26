namespace Azur.Gameplay.Units.World;

public readonly struct UnitUpdateBucketConfig
{
	public readonly EUnitUpdateBucketType bucketType;

	public readonly float timeInterval;

	public readonly int updateCountPerTick;

	public readonly float updatePercentagePerTick;

	public readonly int maxUpdateCountPerTick;

	public readonly bool accumulateDeltaTimePerElement;

	public readonly bool shouldCheckDirty;

	public readonly bool accumulateDeltaTimeWhenLodSkipped;

	private UnitUpdateBucketConfig(EUnitUpdateBucketType bucketType, float timeInterval, int updateCountPerTick, float updatePercentagePerTick, int maxUpdateCountPerTick, bool accumulateDeltaTimePerElement, bool shouldCheckDirty, bool accumulateDeltaTimeWhenLodSkipped)
	{
		this.bucketType = bucketType;
		this.timeInterval = timeInterval;
		this.updateCountPerTick = updateCountPerTick;
		this.updatePercentagePerTick = updatePercentagePerTick;
		this.maxUpdateCountPerTick = maxUpdateCountPerTick;
		this.accumulateDeltaTimePerElement = accumulateDeltaTimePerElement;
		this.shouldCheckDirty = shouldCheckDirty;
		this.accumulateDeltaTimeWhenLodSkipped = accumulateDeltaTimeWhenLodSkipped;
	}

	public static UnitUpdateBucketConfig CreateEveryFrame(bool shouldCheckDirty = false, bool accumulateDeltaTimeWhenLodSkipped = false)
	{
		return new UnitUpdateBucketConfig(EUnitUpdateBucketType.EveryFrame, 0f, 0, 0f, 0, accumulateDeltaTimePerElement: false, shouldCheckDirty, accumulateDeltaTimeWhenLodSkipped);
	}

	public static UnitUpdateBucketConfig CreateTimeInterval(float timeInterval, bool shouldCheckDirty = false, bool accumulateDeltaTimeWhenLodSkipped = false)
	{
		return new UnitUpdateBucketConfig(EUnitUpdateBucketType.TimeInterval, timeInterval, 0, 0f, 0, accumulateDeltaTimePerElement: false, shouldCheckDirty, accumulateDeltaTimeWhenLodSkipped);
	}

	public static UnitUpdateBucketConfig CreateRoundRobin(int updateCountPerTick, bool accumulateDeltaTimePerElement, bool shouldCheckDirty = false, bool accumulateDeltaTimeWhenLodSkipped = false)
	{
		return new UnitUpdateBucketConfig(EUnitUpdateBucketType.RoundRobin, 0f, updateCountPerTick, 0f, 0, accumulateDeltaTimePerElement, shouldCheckDirty, accumulateDeltaTimeWhenLodSkipped);
	}

	public static UnitUpdateBucketConfig CreateDynamicRoundRobin(float updatePercentagePerTick, int maxUpdateCountPerTick, bool accumulateDeltaTimePerElement, bool shouldCheckDirty = false, bool accumulateDeltaTimeWhenLodSkipped = false)
	{
		return new UnitUpdateBucketConfig(EUnitUpdateBucketType.DynamicRoundRobin, 0f, 0, updatePercentagePerTick, maxUpdateCountPerTick, accumulateDeltaTimePerElement, shouldCheckDirty, accumulateDeltaTimeWhenLodSkipped);
	}
}
