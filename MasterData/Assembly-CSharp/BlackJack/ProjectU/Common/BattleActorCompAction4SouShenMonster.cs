namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4SouShenMonster : BattleActorCompAction
{
	private BattleActorSouShenMonster _0024bN;

	public BattleActorCompAction4SouShenMonster(IBattleActorCharCompOwner p1)
		: base(p1)
	{
		_0024bN = p1 as BattleActorSouShenMonster;
	}

	public override void _0024yRC(bool p1)
	{
		_0024bN._0024iHA();
		base._0024yRC(p1);
	}
}
