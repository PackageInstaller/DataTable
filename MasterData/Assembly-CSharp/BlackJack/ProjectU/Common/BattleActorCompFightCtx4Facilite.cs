namespace BlackJack.ProjectU.Common;

public class BattleActorCompFightCtx4Facilite : BattleActorCompFightCtx
{
	public BattleActorCompFightCtx4Facilite(IBattleActorCompOwner _1, int _1, int _1)
		: base(_1, _1, _1)
	{
	}

	public override void _0024DgC(DamageInfo _1)
	{
	}

	public override int _0024egC(HealInfo _1, bool _1 = false)
	{
		return 0;
	}

	public override int _0024EgC(HealInfo _1)
	{
		return 0;
	}

	public override void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
	}

	public override bool _0024rfC()
	{
		return false;
	}

	protected override int _0024epC()
	{
		return 100;
	}

	protected override int _0024EpC()
	{
		return 100;
	}
}
