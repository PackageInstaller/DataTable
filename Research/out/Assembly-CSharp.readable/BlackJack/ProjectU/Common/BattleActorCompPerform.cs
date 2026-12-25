using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPerform : BattleActorCompBase, IBattleActorCompPerform, IBattleActorComp, ICommonActorComp, IBattleActorPerform
{
	private IBattleActorCompMoveable _0024ao;

	public BattleActorCompPerform(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024ao = ((IBattleActorCharCompOwner)m_owner)._0024KtC();
		return true;
	}

	public void _0024skC(IEnumerable<GridPosition> p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		_0024ao._0024zqC(p1, p2, p3, p4);
	}

	public void _0024SkC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		_0024ao._0024ZqC(p1, p2, p3, p4);
	}

	public void _0024tkC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false)
	{
		_0024ao._0024aQC(p1, p2, p3, p4);
	}
}
