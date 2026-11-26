namespace Lens.Gameplay.World.Tools;

public class BattleSlotInfoMono : BattleMonoBehaviour
{
	public BattleSlotInfo battleSlotInfo;

	public override BattleSerializable GetSerData()
	{
		return battleSlotInfo;
	}
}
