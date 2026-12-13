using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompStoreFake : BattleCompBase, IBattleCompStore, IBattleCompBase, IBattleStore
{
	public BattleCompStoreFake(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024Jcd(BattleActorBase _1, List<int> _1, out int _1)
	{
		_1 = 1112;
		return false;
	}

	public bool _0024kcd(BattleActorBase _1, List<int> _1, out int _1)
	{
		_1 = 1112;
		return false;
	}

	public void _0024WZC(out List<int> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024xZC(int _1)
	{
		return 0;
	}

	public bool _0024XZC(int _1)
	{
		return true;
	}
}
