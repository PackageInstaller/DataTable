using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public class DungeonEntrustComponentData : IDungeonComponentData, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public DungeonPlayingManager playingManager { get; private set; }

	public void OnReset()
	{
		playingManager = null;
	}
}
