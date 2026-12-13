namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4SouShenMonster : BattleActorCompAction
{
	private BattleActorSouShenMonster _0024aN;

	public BattleActorCompAction4SouShenMonster(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		_0024aN = _1 as BattleActorSouShenMonster;
	}

	public override void _0024dMC(bool _1)
	{
		_0024aN._0024WhA();
		base._0024dMC(_1);
	}
}
