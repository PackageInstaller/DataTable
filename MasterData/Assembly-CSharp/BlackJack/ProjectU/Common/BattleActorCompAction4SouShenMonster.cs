namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4SouShenMonster : BattleActorCompAction
{
	private BattleActorSouShenMonster _0024Vn;

	public BattleActorCompAction4SouShenMonster(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		_0024Vn = _1 as BattleActorSouShenMonster;
	}

	public override void _0024ZQC(bool _1)
	{
		_0024Vn._0024ThA();
		base._0024ZQC(_1);
	}
}
