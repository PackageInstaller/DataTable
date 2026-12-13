using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkillEnv : BattleActorCompBase, IBattleActorCompSkillEnv, ISkillEnv, IBattleActorComp, ICommonActorComp
{
	private IBattleActorBufContainer _0024mL;

	private IBattleActorCompEventPipe _0024ML;

	private IPropertiesProvider _0024nL;

	private IBattleActorCompSkill _0024NL;

	public BattleActorCompSkillEnv(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024NL = m_owner._0024XNC();
		if (m_owner is BattleActorChar)
		{
			_0024mL = (m_owner as IBattleActorCharCompOwner)._0024WNC();
		}
		_0024ML = m_owner._0024TNC();
		_0024nL = m_owner._0024UNC();
		return true;
	}

	public IBattleActorEnv _0024JmC()
	{
		return m_owner._0024tNC();
	}

	private bool _0024kmC(BattleActorBase _1)
	{
		return _0024yX(_1);
	}

	bool ISkillEnv._0024zpC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kmC
		return this._0024kmC(_1);
	}

	private bool _0024yX(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		BattleTeamType battleTeamType2 = _1._0024kbC();
		return BattleTeamTypeRelationship._0024gyA(battleTeamType, battleTeamType2);
	}

	private bool _0024KmC(BattleActorBase _1)
	{
		return _0024YX(_1);
	}

	bool ISkillEnv._0024ZpC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KmC
		return this._0024KmC(_1);
	}

	private bool _0024YX(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024kbC();
		BattleTeamType battleTeamType2 = _1._0024kbC();
		return !BattleTeamTypeRelationship._0024gyA(battleTeamType, battleTeamType2);
	}

	private bool _0024lmC(BattleActorBase _1)
	{
		return _1._0024ebC() != BattleActorType.Invalid;
	}

	bool ISkillEnv._0024aPC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lmC
		return this._0024lmC(_1);
	}

	private void _0024LmC(IEnumerator _1)
	{
		m_owner._0024tNC()._0024nAd(_1);
	}

	void ISkillEnv._0024APC(IEnumerator _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LmC
		this._0024LmC(_1);
	}

	private List<ActorBufBase> _0024mmC(BufFuncType _1)
	{
		if (_0024mL == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return _0024mL._0024wBC(_1);
	}

	List<ActorBufBase> ISkillEnv._0024bPC(BufFuncType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mmC
		return this._0024mmC(_1);
	}

	private List<ActorBufBase> _0024MmC()
	{
		if (_0024mL == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return _0024mL._0024uBC();
	}

	List<ActorBufBase> ISkillEnv._0024BPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MmC
		return this._0024MmC();
	}

	private ActorSkillBase _0024nmC(int _1)
	{
		return _0024NL._0024XCC(_1);
	}

	ActorSkillBase ISkillEnv._0024cPC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nmC
		return this._0024nmC(_1);
	}

	private BattleGrid _0024NmC(Grid2D _1)
	{
		return m_owner._0024tNC()._0024rad(_1);
	}

	BattleGrid ISkillEnv._0024CPC(Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NmC
		return this._0024NmC(_1);
	}

	private BattleGrid _0024omC(int _1, int _1)
	{
		return m_owner._0024tNC()._0024nUc(_1, _1);
	}

	BattleGrid ISkillEnv._0024dPC(int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $omC
		return this._0024omC(_1, _1);
	}

	public BattleGrid[,] _0024OmC()
	{
		return m_compMap._0024GZc();
	}

	private BattleActorChar _0024pmC()
	{
		return m_owner as BattleActorChar;
	}

	BattleActorChar ISkillEnv._0024DPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pmC
		return this._0024pmC();
	}

	private BattleActorBase _0024PmC()
	{
		return m_owner as BattleActorBase;
	}

	BattleActorBase ISkillEnv._0024ePC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PmC
		return this._0024PmC();
	}

	private ListUsePool<BattleGrid> _0024qmC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1, bool _1, int _1)
	{
		IBattleActorEnv battleActorEnv = m_owner._0024tNC();
		if (_1 && _0024zX(_1))
		{
			_1 = m_owner._0024vNC()._0024WbC();
			_1 = true;
		}
		return SkillFormHelper._0024By(battleActorEnv, _1, _1, _1, _1, _1, _1);
	}

	ListUsePool<BattleGrid> ISkillEnv._0024EPC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1, bool _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qmC
		return this._0024qmC(_1, _1, _1, _1, _1, _1);
	}

	private bool _0024zX(SkillFormType _1)
	{
		if (_1 != SkillFormType.SkillFormType_FanShaped1 && _1 != SkillFormType.SkillFormType_FanShaped2 && _1 != SkillFormType.SkillFormType_FanShaped3 && _1 != SkillFormType.SkillFormType_FanShaped4 && _1 != SkillFormType.SkillFormType_FanShaped5 && _1 != SkillFormType.SkillFormType_FanShaped6 && _1 != SkillFormType.SkillFormType_FanShaped7 && _1 != SkillFormType.SkillFormType_FanShaped8 && _1 != SkillFormType.SkillFormType_FanShaped9 && _1 != SkillFormType.SkillFormType_FanShaped10 && _1 != SkillFormType.SkillFormType_FanShaped11)
		{
			return _1 == SkillFormType.SkillFormType_FanShaped12;
		}
		return true;
	}

	private ListUsePool<BattleGrid> _0024QmC(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		return SkillFormHelper._0024cy(m_owner._0024tNC(), _1, _1, _1);
	}

	ListUsePool<BattleGrid> ISkillEnv._0024fPC(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QmC
		return this._0024QmC(_1, _1, _1);
	}

	private void _0024rmC(ActionProcess _1)
	{
		m_env._0024dZc(_1);
	}

	void ISkillEnv._0024FPC(ActionProcess _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rmC
		this._0024rmC(_1);
	}

	private void _0024RmC(IEnumerable<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
		{
			m_env._0024dZc(item);
		}
	}

	void ISkillEnv._0024gPC(IEnumerable<ActionProcess> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RmC
		this._0024RmC(_1);
	}

	private void _0024smC()
	{
		m_env._0024iZC();
	}

	void ISkillEnv._0024GPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $smC
		this._0024smC();
	}

	private void _0024SmC(LogicEvent _1)
	{
		_0024ML._0024wbC(_1);
	}

	void ISkillEnv._0024hPC(LogicEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SmC
		this._0024SmC(_1);
	}

	public IPropertiesGet _0024tmC(ActorSkillBase _1)
	{
		PropertiesCalculater obj = m_owner._0024JAC()._0024SKC() as PropertiesCalculater;
		obj._0024mw(_0024nL);
		obj._0024mw(_1);
		return obj;
	}

	public bool _0024ZX()
	{
		throw new NotImplementedException();
	}

	public PropertiesCache _0024ay()
	{
		throw new NotImplementedException();
	}
}
