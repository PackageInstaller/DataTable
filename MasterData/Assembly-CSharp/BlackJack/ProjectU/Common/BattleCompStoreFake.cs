using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompStoreFake : BattleCompBase, IBattleCompStore, IBattleCompBase, IBattleStore
{
	public BattleCompStoreFake(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024LGd(BattleActorBase _1, List<int> _1, out int _1)
	{
		_1 = 1112;
		return false;
	}

	public bool _0024mGd(BattleActorBase _1, List<int> _1, out int _1)
	{
		_1 = 1112;
		return false;
	}

	public void _0024Yed(out List<int> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyListInts;
	}

	public int _0024zed(int _1)
	{
		return 0;
	}

	public bool _0024Zed(int _1)
	{
		return true;
	}
}
