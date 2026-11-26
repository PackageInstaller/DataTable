using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Dungeon;

public class DungeonStatusData : IDungeonComponentData, IClass
{
	public EChallengeState state;

	public long startTime;

	public long limitTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		state = EChallengeState.None;
		startTime = 0L;
		limitTime = 0L;
	}
}
