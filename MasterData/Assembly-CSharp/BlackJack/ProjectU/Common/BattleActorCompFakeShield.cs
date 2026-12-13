using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public sealed class BattleActorCompFakeShield : BattleActorCompBase, IBattleActorCompShield, IBattleActorComp, ICommonActorComp, IBattleActorShield, IBufProvider
{
	public BattleActorCompFakeShield(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024VjC()
	{
		return false;
	}

	public bool _0024wjC()
	{
		return true;
	}

	public bool _0024WjC()
	{
		return true;
	}

	public int _0024xjC()
	{
		return 0;
	}

	public int _0024XjC()
	{
		return 0;
	}

	public int _0024yjC()
	{
		return 0;
	}

	public void _0024YjC(int _1)
	{
	}

	public int _0024zjC()
	{
		return 0;
	}

	public void _0024ZjC()
	{
	}

	public int _0024aJC(HealInfo _1)
	{
		return 0;
	}

	public void _0024rrC(DamageInfo _1)
	{
	}

	public void _0024RrC(DamageInfo _1)
	{
	}

	public void _0024srC(bool _1, int _1)
	{
	}

	public void _0024XbA(bool _1 = false)
	{
	}

	public void _0024ybA()
	{
	}

	public int _0024AJC()
	{
		return -1;
	}

	public void _0024bJC(int _1)
	{
	}

	public void _0024BJC(int _1)
	{
	}

	public void _0024cJC()
	{
	}

	public void _0024CJC()
	{
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.ShieldApply;
	}

	public IEnumerable<int> _0024lnC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
