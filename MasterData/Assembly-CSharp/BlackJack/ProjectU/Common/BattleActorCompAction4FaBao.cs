using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4FaBao : BattleActorCompAction, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	public BattleActorCompAction4FaBao(IBattleActorCharCompOwner p1)
		: base(p1)
	{
	}

	public new bool _0024GkC()
	{
		return false;
	}

	public new bool _0024ikC()
	{
		return true;
	}

	public new bool _0024IkC()
	{
		return false;
	}

	public new bool _0024vHC(bool p1 = true)
	{
		return true;
	}

	public new bool _0024jkC()
	{
		return false;
	}

	public new bool _0024JkC()
	{
		return true;
	}

	public new void _0024lkC()
	{
	}

	public new void _0024nkC(bool p1 = true)
	{
	}

	public new void _0024PkC()
	{
	}

	public new void _0024qkC(bool p1)
	{
	}

	public new bool _0024QkC()
	{
		return false;
	}

	public new bool _0024rkC()
	{
		return false;
	}

	public new void _0024RkC()
	{
	}

	public override void _0024WRC(int p1)
	{
		if (m_owner is BattleActorFaBao battleActorFaBao)
		{
			battleActorFaBao._0024cGC()?._0024tvC(p1);
		}
	}

	public new void _0024tRC(bool p1 = false, BattleActorBase p2 = null)
	{
	}

	public new void _0024TRC(bool p1 = false, BattleActorBase p2 = null)
	{
	}

	public new void _0024uRC(int p1, bool p2 = false)
	{
	}

	public new void _0024wRC(int p1, IEnumerable<int> p2)
	{
	}

	public new void _0024vRC(int p1, IEnumerable<int> p2, ActorBufBase p3)
	{
	}

	public new void _0024VRC(int p1)
	{
	}

	public new void _0024URC(int p1)
	{
	}

	public new void _0024ZRC()
	{
	}

	public override void _0024CsC(string p1 = "")
	{
	}

	public new void _0024BsC()
	{
	}
}
