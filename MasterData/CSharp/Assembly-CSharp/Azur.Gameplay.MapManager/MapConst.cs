namespace Azur.Gameplay.MapManager;

public class MapConst
{
	public enum CollectionStatus
	{
		Working = 1,
		NotSetPet,
		Pause,
		Free,
		UnFixed,
		Full,
		CanCollect
	}

	public enum mapKiboStatus
	{
		notCondition = 1,
		notSamsung = 2,
		notAllCurrently = 1000
	}
}
