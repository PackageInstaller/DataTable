using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Dungeon;

public class DungeonTargetSetStatus : IDungeonComponentData, IClass
{
	public int index;

	public EChallengeState state;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		index = 0;
		state = EChallengeState.None;
	}
}
