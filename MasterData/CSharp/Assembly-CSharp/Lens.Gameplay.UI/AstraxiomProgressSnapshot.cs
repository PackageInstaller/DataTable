namespace Lens.Gameplay.UI;

public readonly struct AstraxiomProgressSnapshot
{
	public int RegionId { get; }

	public int CurrentLv { get; }

	public int CurrentStageSubmitted { get; }

	public int TotalSubmitted { get; }

	public AstraxiomProgressSnapshot(int regionId, int currentLv, int currentStageSubmitted, int totalSubmitted)
	{
		RegionId = regionId;
		CurrentLv = currentLv;
		CurrentStageSubmitted = currentStageSubmitted;
		TotalSubmitted = totalSubmitted;
	}
}
