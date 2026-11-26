namespace Azur.Gameplay.Units.World;

internal readonly struct WorldUnitUpdateLodDistanceConfig
{
	internal readonly EWorldUnitUpdateLodLevel lodLevel;

	internal readonly float maxDistance;

	internal readonly int updateFrequencyDivisor;

	internal float updateFrequencyFactor => 1f / (float)updateFrequencyDivisor;

	internal WorldUnitUpdateLodDistanceConfig(EWorldUnitUpdateLodLevel lodLevel, float maxDistance, int updateFrequencyDivisor)
	{
		this.lodLevel = lodLevel;
		this.maxDistance = maxDistance;
		this.updateFrequencyDivisor = updateFrequencyDivisor;
	}
}
