using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4FaBao : BattleActorCompAction, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	public BattleActorCompAction4FaBao(IBattleActorCharCompOwner _1)
		: base(_1)
	{
	}

	public new bool _0024OEC()
	{
		return false;
	}

	public new bool _0024qEC()
	{
		return true;
	}

	public new bool _0024QEC()
	{
		return false;
	}

	public new bool _0024DCC(bool _1 = true)
	{
		return true;
	}

	public new bool _0024rEC()
	{
		return false;
	}

	public new bool _0024REC()
	{
		return true;
	}

	public new void _0024tEC()
	{
	}

	public new void _0024vEC(bool _1 = true)
	{
	}

	public new void _0024VEC()
	{
	}

	public new void _0024wEC(bool _1)
	{
	}

	public new bool _0024WEC()
	{
		return false;
	}

	public new bool _0024xEC()
	{
		return false;
	}

	public new void _0024XEC()
	{
	}

	public override void _0024BMC(int _1)
	{
		if (m_owner is BattleActorFaBao battleActorFaBao)
		{
			battleActorFaBao._0024KbC()?._0024vPC(_1);
		}
	}

	public new void _0024ymC(bool _1 = false, BattleActorBase _1 = null)
	{
	}

	public new void _0024YmC(bool _1 = false, BattleActorBase _1 = null)
	{
	}

	public new void _0024zmC(int _1, bool _1 = false)
	{
	}

	public new void _0024bMC(int _1, IEnumerable<int> _1)
	{
	}

	public new void _0024aMC(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
	}

	public new void _0024AMC(int _1)
	{
	}

	public new void _0024ZmC(int _1)
	{
	}

	public new void _0024EMC()
	{
	}

	public override void _0024HMC(string _1 = "")
	{
	}

	public new void _0024GMC()
	{
	}
}
