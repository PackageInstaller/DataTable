using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieComAction : BattleActorCompBase, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	private IBattleActorCompFightCtx _0024Zo;

	protected new IBattleActorCharCompOwner m_owner;

	protected bool m_isRetreat;

	public BattleFacilitieComAction(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024Zo = m_owner._0024wNC();
		return true;
	}

	public void _0024ymC(bool _1 = false, BattleActorBase _1 = null)
	{
		_0024IMC();
		m_compBasicCtx._0024dbC();
		m_compBasicCtx._0024ukC();
		m_compBasicCtx._0024tkC();
		m_compBasicCtx._0024ykC();
	}

	public void _0024YmC(bool _1 = false, BattleActorBase _1 = null)
	{
	}

	public void _0024zmC(int _1, bool _1 = false)
	{
	}

	public void _0024bMC(int _1, IEnumerable<int> _1)
	{
	}

	protected int _0024NcA(int _1)
	{
		return _1;
	}

	public void _0024ZmC(int _1)
	{
	}

	public void _0024AMC(int _1)
	{
	}

	public void _0024cMC(int _1)
	{
	}

	public void _0024CMC(int _1)
	{
	}

	public void _0024FMC()
	{
	}

	public void _0024gMC()
	{
	}

	public void _0024aMC(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
	}

	public void _0024dMC(bool _1)
	{
		LogicEventPostActionExec logicEventPostActionExec = new LogicEventPostActionExec(_1: false);
		m_owner._0024TNC()._0024wbC(logicEventPostActionExec);
		m_owner._0024WNC()._0024RBC();
	}

	public void _0024DMC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_owner._0024TNC()._0024wbC(logicEventDefault);
	}

	public bool _0024qEC()
	{
		return true;
	}

	public bool _0024QEC()
	{
		return false;
	}

	public bool _0024rEC()
	{
		return false;
	}

	public bool _0024DCC(bool _1 = true)
	{
		return true;
	}

	public bool _0024REC()
	{
		return true;
	}

	public bool _0024sEC()
	{
		return m_isRetreat;
	}

	public void _0024SEC()
	{
		m_isRetreat = true;
		m_env._0024nzC((BattleActorChar)m_owner);
	}

	public void _0024tEC()
	{
	}

	public void _0024TEC()
	{
	}

	public void _0024uEC()
	{
	}

	public bool _0024UEC()
	{
		return false;
	}

	public void _0024eMC()
	{
		m_isRetreat = false;
	}

	public void _0024EMC()
	{
		throw new NotImplementedException();
	}

	public void _0024fMC()
	{
	}

	public void _0024hMC(bool _1)
	{
	}

	public void _0024HMC(string _1 = "")
	{
	}

	public void _0024BMC(int _1)
	{
	}

	public bool _0024OEC()
	{
		return false;
	}

	public void _0024pEC(bool _1)
	{
	}

	public void _0024vEC(bool _1 = true)
	{
		throw new NotImplementedException();
	}

	public void _0024VEC()
	{
	}

	public void _0024wEC(bool _1)
	{
	}

	public bool _0024WEC()
	{
		return false;
	}

	public bool _0024xEC()
	{
		return false;
	}

	public void _0024XEC()
	{
	}

	public void _0024iMC(int _1)
	{
	}

	public void _0024IMC()
	{
	}

	public bool _0024PEC()
	{
		return true;
	}

	protected void _0024ocA()
	{
	}

	public void _0024GMC()
	{
	}
}
