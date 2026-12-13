using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleFacilitieComAction : BattleActorCompBase, IBattleActorCompAction, IBattleActorComp, ICommonActorComp, IBattleActorAction
{
	private IBattleActorCompFightCtx _0024to;

	protected new IBattleActorCharCompOwner m_owner;

	protected bool m_isRetreat;

	public BattleFacilitieComAction(IBattleActorCharCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024to = m_owner._0024tsC();
		return true;
	}

	public void _0024UQC(bool _1 = false, BattleActorBase _1 = null)
	{
		_0024frC();
		m_compBasicCtx._0024zfC();
		m_compBasicCtx._0024QOC();
		m_compBasicCtx._0024POC();
		m_compBasicCtx._0024UOC();
	}

	public void _0024vQC(bool _1 = false, BattleActorBase _1 = null)
	{
	}

	public void _0024VQC(int _1, bool _1 = false)
	{
	}

	public void _0024XQC(int _1, IEnumerable<int> _1)
	{
	}

	protected int _0024lcA(int _1)
	{
		return _1;
	}

	public void _0024wQC(int _1)
	{
	}

	public void _0024xQC(int _1)
	{
	}

	public void _0024YQC(int _1)
	{
	}

	public void _0024zQC(int _1)
	{
	}

	public void _0024crC()
	{
	}

	public void _0024CrC()
	{
	}

	public void _0024WQC(int _1, IEnumerable<int> _1, ActorBufBase _1)
	{
	}

	public void _0024ZQC(bool _1)
	{
		LogicEventPostActionExec logicEventPostActionExec = new LogicEventPostActionExec(_1: false);
		m_owner._0024QsC()._0024sFC(logicEventPostActionExec);
		m_owner._0024TsC()._0024ngC();
	}

	public void _0024arC()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd);
		m_owner._0024QsC()._0024sFC(logicEventDefault);
	}

	public bool _0024mjC()
	{
		return true;
	}

	public bool _0024MjC()
	{
		return false;
	}

	public bool _0024njC()
	{
		return false;
	}

	public bool _0024zGC(bool _1 = true)
	{
		return true;
	}

	public bool _0024NjC()
	{
		return true;
	}

	public bool _0024ojC()
	{
		return m_isRetreat;
	}

	public void _0024OjC()
	{
		m_isRetreat = true;
		m_env._0024pDd((BattleActorChar)m_owner);
	}

	public void _0024pjC()
	{
	}

	public void _0024PjC()
	{
	}

	public void _0024qjC()
	{
	}

	public bool _0024QjC()
	{
		return false;
	}

	public void _0024ArC()
	{
		m_isRetreat = false;
	}

	public void _0024brC()
	{
		throw new NotImplementedException();
	}

	public void _0024BrC()
	{
	}

	public void _0024DrC(bool _1)
	{
	}

	public void _0024erC(string _1 = "")
	{
	}

	public void _0024yQC(int _1)
	{
	}

	public bool _0024KjC()
	{
		return false;
	}

	public void _0024ljC(bool _1)
	{
	}

	public void _0024rjC(bool _1 = true)
	{
		throw new NotImplementedException();
	}

	public void _0024RjC()
	{
	}

	public void _0024sjC(bool _1)
	{
	}

	public bool _0024SjC()
	{
		return false;
	}

	public bool _0024tjC()
	{
		return false;
	}

	public void _0024TjC()
	{
	}

	public void _0024ErC(int _1)
	{
	}

	public void _0024frC()
	{
	}

	public bool _0024LjC()
	{
		return true;
	}

	protected void _0024LcA()
	{
	}

	public void _0024drC()
	{
	}
}
