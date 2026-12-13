using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPerform : BattleActorCompBase, IBattleActorCompPerform, IBattleActorComp, ICommonActorComp, IBattleActorPerform
{
	private IBattleActorCompMoveable _0024UN;

	public BattleActorCompPerform(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024UN = ((IBattleActorCharCompOwner)m_owner)._0024msC();
		return true;
	}

	public void _0024ujC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		_0024UN._0024APC(_1, _1, _1, _1);
	}

	public void _0024UjC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		_0024UN._0024bPC(_1, _1, _1, _1);
	}

	public void _0024vjC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		_0024UN._0024BPC(_1, _1, _1, _1);
	}
}
