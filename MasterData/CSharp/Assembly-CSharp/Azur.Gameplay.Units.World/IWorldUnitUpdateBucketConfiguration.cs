namespace Azur.Gameplay.Units.World;

internal interface IWorldUnitUpdateBucketConfiguration
{
	void SetUpdateConfiguration(EWorldUnitUpdateCondition updateCondition, EWorldUnitUpdateLodMode updateLodMode, bool accumulateDeltaTimeWhenLodSkipped);
}
