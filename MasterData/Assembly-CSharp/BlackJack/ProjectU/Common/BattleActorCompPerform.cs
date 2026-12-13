using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPerform : BattleActorCompBase, IBattleActorCompPerform, IBattleActorComp, ICommonActorComp, IBattleActorPerform
{
	private IBattleActorCompMoveable _0024zN;

	public BattleActorCompPerform(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024zN = ((IBattleActorCharCompOwner)m_owner)._0024pNC();
		return true;
	}

	public void _0024yEC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		_0024zN._0024elC(_1, _1, _1, _1);
	}

	public void _0024YEC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		_0024zN._0024ElC(_1, _1, _1, _1);
	}

	public void _0024zEC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false)
	{
		_0024zN._0024flC(_1, _1, _1, _1);
	}
}
