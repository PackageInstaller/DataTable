using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public sealed class BattleActorCompFakeShield : BattleActorCompBase, IBattleActorCompShield, IBattleActorComp, ICommonActorComp, IBattleActorShield, IBufProvider
{
	public BattleActorCompFakeShield(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024ZEC()
	{
		return false;
	}

	public bool _0024afC()
	{
		return true;
	}

	public bool _0024AfC()
	{
		return true;
	}

	public int _0024bfC()
	{
		return 0;
	}

	public int _0024BfC()
	{
		return 0;
	}

	public int _0024cfC()
	{
		return 0;
	}

	public void _0024CfC(int _1)
	{
	}

	public int _0024dfC()
	{
		return 0;
	}

	public void _0024DfC()
	{
	}

	public int _0024efC(HealInfo _1)
	{
		return 0;
	}

	public void _0024UMC(DamageInfo _1)
	{
	}

	public void _0024vMC(DamageInfo _1)
	{
	}

	public void _0024VMC(bool _1, int _1)
	{
	}

	public void _0024zbA(bool _1 = false)
	{
	}

	public void _0024ZbA()
	{
	}

	public int _0024EfC()
	{
		return -1;
	}

	public void _0024ffC(int _1)
	{
	}

	public void _0024FfC(int _1)
	{
	}

	public void _0024gfC()
	{
	}

	public void _0024iBC()
	{
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.ShieldApply;
	}

	public IEnumerable<int> _0024OIC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
