using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public class DungeonChallengeSetData : IDungeonComponentData, IClass
{
	public int serverStar;

	public int dungeonId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		serverStar = 0;
		dungeonId = 0;
	}
}
