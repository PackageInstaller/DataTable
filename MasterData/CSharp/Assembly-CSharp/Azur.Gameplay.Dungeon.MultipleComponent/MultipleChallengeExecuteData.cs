using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleChallengeExecuteData : IDungeonComponentData, IClass
{
	public int dungeonSceneId;

	public int serverStar;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		dungeonSceneId = 0;
		serverStar = 0;
	}
}
