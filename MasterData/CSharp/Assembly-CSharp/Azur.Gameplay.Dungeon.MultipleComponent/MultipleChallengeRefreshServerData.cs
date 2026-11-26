using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleChallengeRefreshServerData : IDungeonComponentData, IClass
{
	public int serverStar;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		serverStar = 0;
	}
}
