namespace BlackJack.ProjectU.Common;

public class BattleActorCompFightCtx4Facilite : BattleActorCompFightCtx
{
	public BattleActorCompFightCtx4Facilite(IBattleActorCompOwner _1, int _1, int _1)
		: base(_1, _1, _1)
	{
	}

	public override void _0024HBC(DamageInfo _1)
	{
	}

	public override int _0024IBC(HealInfo _1, bool _1 = false)
	{
		return 0;
	}

	public override int _0024jBC(HealInfo _1)
	{
		return 0;
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
	}

	public override bool _0024vAC()
	{
		return false;
	}

	protected override int _0024HKC()
	{
		return 100;
	}

	protected override int _0024iKC()
	{
		return 100;
	}
}
