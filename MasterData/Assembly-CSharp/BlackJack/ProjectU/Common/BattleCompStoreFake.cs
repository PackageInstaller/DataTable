using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompStoreFake : BattleCompBase, IBattleCompStore, IBattleCompBase, IBattleStore
{
	public BattleCompStoreFake(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024NHd(BattleActorBase p1, List<int> p2, out int p3)
	{
		p3 = 1112;
		return false;
	}

	public bool _0024oHd(BattleActorBase p1, List<int> p2, out int p3)
	{
		p3 = 1112;
		return false;
	}

	public void _0024AFd(out List<int> p1)
	{
		p1 = EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024bFd(int p1)
	{
		return 0;
	}

	public bool _0024BFd(int p1)
	{
		return true;
	}
}
