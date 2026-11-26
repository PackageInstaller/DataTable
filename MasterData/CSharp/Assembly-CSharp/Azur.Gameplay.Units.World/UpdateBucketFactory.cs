using Azur.Gameplay.Log;

namespace Azur.Gameplay.Units.World;

public sealed class UpdateBucketFactory
{
	public IUpdateBucket<TUpdate> Create<TUpdate>(in UnitUpdateBucketConfig config) where TUpdate : class, IUnitBaseUpdate<TUpdate>
	{
		return Create<TUpdate>(in config, EWorldUnitUpdateCondition.None, EWorldUnitUpdateLodMode.None);
	}

	internal IUpdateBucket<TUpdate> Create<TUpdate>(in UnitUpdateBucketConfig config, EUnitUpdateType updateType) where TUpdate : class, IUnitBaseUpdate<TUpdate>
	{
		return Create<TUpdate>(in config, GetUpdateCondition(updateType), GetUpdateLodMode(updateType));
	}

	private IUpdateBucket<TUpdate> Create<TUpdate>(in UnitUpdateBucketConfig config, EWorldUnitUpdateCondition updateCondition, EWorldUnitUpdateLodMode updateLodMode) where TUpdate : class, IUnitBaseUpdate<TUpdate>
	{
		BaseWorldUnitUpdateBucket<TUpdate> baseWorldUnitUpdateBucket;
		switch (config.bucketType)
		{
		case EUnitUpdateBucketType.EveryFrame:
			baseWorldUnitUpdateBucket = new EveryFrameUpdateBucket<TUpdate>(config.shouldCheckDirty);
			break;
		case EUnitUpdateBucketType.TimeInterval:
			baseWorldUnitUpdateBucket = new TimeIntervalUpdateBucket<TUpdate>(config.timeInterval, config.shouldCheckDirty);
			break;
		case EUnitUpdateBucketType.RoundRobin:
			baseWorldUnitUpdateBucket = new RoundRobinUpdateBucket<TUpdate>(config.updateCountPerTick, config.accumulateDeltaTimePerElement, config.shouldCheckDirty);
			break;
		case EUnitUpdateBucketType.DynamicRoundRobin:
			baseWorldUnitUpdateBucket = new DynamicRoundRobinUpdateBucket<TUpdate>(config.updatePercentagePerTick, config.maxUpdateCountPerTick, config.accumulateDeltaTimePerElement, config.shouldCheckDirty);
			break;
		default:
			MJLog.LogError("Update bucket type is not supported by the factory. Type: {0}", config.bucketType, ELogModule.World);
			return null;
		}
		((IWorldUnitUpdateBucketConfiguration)baseWorldUnitUpdateBucket).SetUpdateConfiguration(updateCondition, updateLodMode, config.accumulateDeltaTimeWhenLodSkipped);
		return baseWorldUnitUpdateBucket;
	}

	private static EWorldUnitUpdateCondition GetUpdateCondition(EUnitUpdateType updateType)
	{
		switch (updateType)
		{
		case EUnitUpdateType.UnitUpdate:
		case EUnitUpdateType.UnitComponentUpdate:
			return EWorldUnitUpdateCondition.CanUpdate;
		case EUnitUpdateType.UnitWorldUpdate:
		case EUnitUpdateType.UnitComponentWorldUpdate:
			return EWorldUnitUpdateCondition.CanWorldUpdate;
		default:
			return EWorldUnitUpdateCondition.None;
		}
	}

	private static EWorldUnitUpdateLodMode GetUpdateLodMode(EUnitUpdateType updateType)
	{
		return updateType switch
		{
			EUnitUpdateType.UnitUpdate => EWorldUnitUpdateLodMode.UnitUpdate, 
			EUnitUpdateType.UnitWorldUpdate => EWorldUnitUpdateLodMode.UnitWorldUpdate, 
			EUnitUpdateType.UnitComponentUpdate => EWorldUnitUpdateLodMode.ComponentUpdate, 
			EUnitUpdateType.UnitComponentWorldUpdate => EWorldUnitUpdateLodMode.ComponentWorldUpdate, 
			_ => EWorldUnitUpdateLodMode.None, 
		};
	}
}
