using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleSettleServerData : IDungeonComponentData, IClass
{
	public PlayingMangerData.EPlayingManagerStage status;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		status = PlayingMangerData.EPlayingManagerStage.ENone;
	}
}
