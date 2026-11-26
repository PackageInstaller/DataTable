using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public class DungeonCreateWorldObject : IDungeonComponentData, IClass
{
	public int worldMapId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		worldMapId = 0;
	}
}
