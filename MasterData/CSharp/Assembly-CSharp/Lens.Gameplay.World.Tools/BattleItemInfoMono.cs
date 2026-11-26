namespace Lens.Gameplay.World.Tools;

public class BattleItemInfoMono : BattleMonoBehaviour
{
	public BattleItemInfo battleItemInfo;

	public override BattleSerializable GetSerData()
	{
		return battleItemInfo;
	}
}
