using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleStoryRefreshServerData : IDungeonComponentData, IClass
{
	public int storyId;

	public int targetId;

	public uint startTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		storyId = 0;
		targetId = 0;
		startTime = 0u;
	}
}
