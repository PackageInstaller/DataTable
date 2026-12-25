using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public sealed class BattleActorCompFakeShield : BattleActorCompBase, IBattleActorCompShield, IBattleActorComp, ICommonActorComp, IBattleActorShield, IBufProvider
{
	public BattleActorCompFakeShield(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024TkC()
	{
		return false;
	}

	public bool _0024ukC()
	{
		return true;
	}

	public bool _0024UkC()
	{
		return true;
	}

	public int _0024vkC()
	{
		return 0;
	}

	public int _0024VkC()
	{
		return 0;
	}

	public int _0024wkC()
	{
		return 0;
	}

	public void _0024WkC(int p1)
	{
	}

	public int _0024xkC()
	{
		return 0;
	}

	public void _0024XkC()
	{
	}

	public int _0024ykC(HealInfo p1)
	{
		return 0;
	}

	public void _0024PsC(DamageInfo p1)
	{
	}

	public void _0024qsC(DamageInfo p1)
	{
	}

	public void _0024QsC(bool p1, int p2)
	{
	}

	public void _0024BBA(bool p1 = false)
	{
	}

	public void _0024cBA()
	{
	}

	public int _0024YkC()
	{
		return -1;
	}

	public void _0024zkC(int p1)
	{
	}

	public void _0024ZkC(int p1)
	{
	}

	public void _0024aKC()
	{
	}

	public void _0024ZGC()
	{
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.ShieldApply;
	}

	public IEnumerable<int> _0024JoC()
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
