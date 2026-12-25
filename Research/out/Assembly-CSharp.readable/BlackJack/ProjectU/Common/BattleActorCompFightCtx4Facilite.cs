namespace BlackJack.ProjectU.Common;

public class BattleActorCompFightCtx4Facilite : BattleActorCompFightCtx
{
	public BattleActorCompFightCtx4Facilite(IBattleActorCompOwner p1, int p2, int p3)
		: base(p1, p2, p3)
	{
	}

	public override void _0024zGC(DamageInfo p1)
	{
	}

	public override int _0024ahC(HealInfo p1, bool p2 = false)
	{
		return 0;
	}

	public override int _0024AhC(HealInfo p1)
	{
		return 0;
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
	}

	public override bool _0024MgC()
	{
		return false;
	}

	protected override int _0024CqC()
	{
		return 100;
	}

	protected override int _0024dqC()
	{
		return 100;
	}
}
