namespace Azur.Gameplay.Units.World;

public interface IWorldUnitUpdateLodInfo
{
	uint LODVersion { get; }

	EWorldUnitUpdateLodLevel GetUpdateLodLevel();

	float GetUpdateLodFrequencyFactor();
}
