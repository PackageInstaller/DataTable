using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public class DungeonChallengeRefreshData : IDungeonComponentData, IClass
{
	public int serverStar;

	public bool overrideStatus;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		serverStar = 0;
		overrideStatus = false;
	}
}
