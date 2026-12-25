using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieComAction : BattleActorCompBase, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	private IBattleActorCompFightCtx _0024AO;

	protected new IBattleActorCharCompOwner m_owner;

	protected bool m_isRetreat;

	public BattleFacilitieComAction(IBattleActorCharCompOwner p1)
		: base(p1)
	{
		m_owner = p1;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024AO = m_owner._0024RtC();
		return true;
	}

	public bool _0024Ibd()
	{
		return false;
	}

	public void _0024tRC(bool p1 = false, BattleActorBase p2 = null)
	{
		_0024DsC();
		m_compBasicCtx._0024UgC();
		m_compBasicCtx._0024pPC();
		m_compBasicCtx._0024oPC();
		m_compBasicCtx._0024tPC();
	}

	public void _0024TRC(bool p1 = false, BattleActorBase p2 = null)
	{
	}

	public void _0024uRC(int p1, bool p2 = false)
	{
	}

	public void _0024wRC(int p1, IEnumerable<int> p2)
	{
	}

	protected int _0024qcA(int p1)
	{
		return p1;
	}

	public void _0024URC(int p1)
	{
	}

	public void _0024VRC(int p1)
	{
	}

	public void _0024xRC(int p1)
	{
	}

	public void _0024XRC(int p1)
	{
	}

	public void _0024AsC()
	{
	}

	public void _0024bsC()
	{
	}

	public void _0024vRC(int p1, IEnumerable<int> p2, ActorBufBase p3)
	{
	}

	public void _0024yRC(bool p1)
	{
		LogicEventPostActionExec p2 = new LogicEventPostActionExec(p1: false);
		m_owner._0024ptC()._0024NGC(p2);
		m_owner._0024stC()._0024jhC();
	}

	public void _0024YRC()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_owner._0024ptC()._0024NGC(p);
	}

	public bool _0024ikC()
	{
		return true;
	}

	public bool _0024IkC()
	{
		return false;
	}

	public bool _0024jkC()
	{
		return false;
	}

	public bool _0024vHC(bool p1 = true)
	{
		return true;
	}

	public bool _0024JkC()
	{
		return true;
	}

	public bool _0024kkC()
	{
		return m_isRetreat;
	}

	public void _0024KkC()
	{
		m_isRetreat = true;
		m_env._0024rEd((BattleActorChar)m_owner);
	}

	public void _0024lkC()
	{
	}

	public void _0024LkC()
	{
	}

	public void _0024mkC()
	{
	}

	public bool _0024MkC()
	{
		return false;
	}

	public void _0024zRC()
	{
		m_isRetreat = false;
	}

	public void _0024ZRC()
	{
		throw new NotImplementedException();
	}

	public void _0024asC()
	{
	}

	public void _0024csC(bool p1)
	{
	}

	public void _0024CsC(string p1 = "")
	{
	}

	public void _0024WRC(int p1)
	{
	}

	public bool _0024GkC()
	{
		return false;
	}

	public void _0024hkC(bool p1)
	{
	}

	public void _0024NkC()
	{
	}

	public bool _0024okC()
	{
		return false;
	}

	public void _0024OkC()
	{
	}

	public void _0024pkC()
	{
	}

	public void _0024nkC(bool p1 = true)
	{
		throw new NotImplementedException();
	}

	public void _0024PkC()
	{
	}

	public void _0024qkC(bool p1)
	{
	}

	public bool _0024QkC()
	{
		return false;
	}

	public bool _0024rkC()
	{
		return false;
	}

	public void _0024RkC()
	{
	}

	public void _0024dsC(int p1)
	{
	}

	public void _0024DsC()
	{
	}

	public bool _0024HkC()
	{
		return true;
	}

	protected void _0024QcA()
	{
	}

	public void _0024BsC()
	{
	}
}
