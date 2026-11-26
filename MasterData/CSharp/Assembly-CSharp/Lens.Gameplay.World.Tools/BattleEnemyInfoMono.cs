namespace Lens.Gameplay.World.Tools;

public class BattleEnemyInfoMono : BattleMonoBehaviour
{
	public BattleEnemyInfo battleEnemyInfo;

	public override BattleSerializable GetSerData()
	{
		return battleEnemyInfo;
	}
}
