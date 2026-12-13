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

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024NL = m_owner._0024UsC();
		if (m_owner is BattleActorChar)
		{
			_0024mL = (m_owner as IBattleActorCharCompOwner)._0024TsC();
		}
		_0024ML = m_owner._0024QsC();
		_0024nL = m_owner._0024RsC();
		return true;
	}

	public IBattleActorEnv _0024gQC()
	{
		return m_owner._0024qsC();
	}

	private bool _0024GQC(BattleActorBase _1)
	{
		return _0024XX(_1);
	}

	bool ISkillEnv._0024VTC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GQC
		return this._0024GQC(_1);
	}

	private bool _0024XX(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		BattleTeamType battleTeamType2 = _1._0024gFC();
		return BattleTeamTypeRelationship._0024HyA(battleTeamType, battleTeamType2);
	}

	private bool _0024hQC(BattleActorBase _1)
	{
		return _0024yX(_1);
	}

	bool ISkillEnv._0024wTC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hQC
		return this._0024hQC(_1);
	}

	private bool _0024yX(BattleActorBase _1)
	{
		BattleTeamType battleTeamType = m_compBasicCtx._0024gFC();
		BattleTeamType battleTeamType2 = _1._0024gFC();
		return !BattleTeamTypeRelationship._0024HyA(battleTeamType, battleTeamType2);
	}

	private bool _0024HQC(BattleActorBase _1)
	{
		return _1._0024aFC() != BattleActorType.Invalid;
	}

	bool ISkillEnv._0024WTC(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HQC
		return this._0024HQC(_1);
	}

	private void _0024iQC(IEnumerator _1)
	{
		m_owner._0024qsC()._0024pfd(_1);
	}

	void ISkillEnv._0024xTC(IEnumerator _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iQC
		this._0024iQC(_1);
	}

	private List<ActorBufBase> _0024IQC(BufFuncType _1)
	{
		if (_0024mL == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return _0024mL._0024RgC(_1);
	}

	List<ActorBufBase> ISkillEnv._0024XTC(BufFuncType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IQC
		return this._0024IQC(_1);
	}

	private List<ActorBufBase> _0024jQC()
	{
		if (_0024mL == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return _0024mL._0024PgC();
	}

	List<ActorBufBase> ISkillEnv._0024yTC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jQC
		return this._0024jQC();
	}

	private ActorSkillBase _0024JQC(int _1)
	{
		return _0024NL._0024thC(_1);
	}

	ActorSkillBase ISkillEnv._0024YTC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JQC
		return this._0024JQC(_1);
	}

	private BattleGrid _0024kQC(Grid2D _1)
	{
		return m_owner._0024qsC()._0024tEd(_1);
	}

	BattleGrid ISkillEnv._0024zTC(Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kQC
		return this._0024kQC(_1);
	}

	private BattleGrid _0024KQC(int _1, int _1)
	{
		return m_owner._0024qsC()._0024jzc(_1, _1);
	}

	BattleGrid ISkillEnv._0024ZTC(int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KQC
		return this._0024KQC(_1, _1);
	}

	public BattleGrid[,] _0024lQC()
	{
		return m_compMap._0024ceC();
	}

	private BattleActorChar _0024LQC()
	{
		return m_owner as BattleActorChar;
	}

	BattleActorChar ISkillEnv._0024auC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LQC
		return this._0024LQC();
	}

	private BattleActorBase _0024mQC()
	{
		return m_owner as BattleActorBase;
	}

	BattleActorBase ISkillEnv._0024AuC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mQC
		return this._0024mQC();
	}

	private ListUsePool<BattleGrid> _0024MQC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1, bool _1, int _1)
	{
		IBattleActorEnv battleActorEnv = m_owner._0024qsC();
		if (_1 && _0024YX(_1))
		{
			_1 = m_owner._0024ssC()._0024SFC();
			_1 = true;
		}
		return SkillFormHelper._0024by(battleActorEnv, _1, _1, _1, _1, _1, _1);
	}

	ListUsePool<BattleGrid> ISkillEnv._0024buC(BattleGrid _1, SkillFormType _1, BattleDir? _1, bool _1, bool _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MQC
		return this._0024MQC(_1, _1, _1, _1, _1, _1);
	}

	private bool _0024YX(SkillFormType _1)
	{
		if (_1 != SkillFormType.SkillFormType_FanShaped1 && _1 != SkillFormType.SkillFormType_FanShaped2 && _1 != SkillFormType.SkillFormType_FanShaped3 && _1 != SkillFormType.SkillFormType_FanShaped4 && _1 != SkillFormType.SkillFormType_FanShaped5 && _1 != SkillFormType.SkillFormType_FanShaped6 && _1 != SkillFormType.SkillFormType_FanShaped7 && _1 != SkillFormType.SkillFormType_FanShaped8 && _1 != SkillFormType.SkillFormType_FanShaped9 && _1 != SkillFormType.SkillFormType_FanShaped10 && _1 != SkillFormType.SkillFormType_FanShaped11)
		{
			return _1 == SkillFormType.SkillFormType_FanShaped12;
		}
		return true;
	}

	private ListUsePool<BattleGrid> _0024nQC(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		return SkillFormHelper._0024By(m_owner._0024qsC(), _1, _1, _1);
	}

	ListUsePool<BattleGrid> ISkillEnv._0024BuC(BattleGrid _1, SkillFormType _1, BattleDir? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nQC
		return this._0024nQC(_1, _1, _1);
	}

	private void _0024NQC(ActionProcess _1)
	{
		m_env._0024YDC(_1);
	}

	void ISkillEnv._0024cuC(ActionProcess _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NQC
		this._0024NQC(_1);
	}

	private void _0024oQC(IEnumerable<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
		{
			m_env._0024YDC(item);
		}
	}

	void ISkillEnv._0024CuC(IEnumerable<ActionProcess> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oQC
		this._0024oQC(_1);
	}

	private void _0024OQC()
	{
		m_env._0024ked();
	}

	void ISkillEnv._0024duC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OQC
		this._0024OQC();
	}

	private void _0024pQC(LogicEvent _1)
	{
		_0024ML._0024sFC(_1);
	}

	void ISkillEnv._0024DuC(LogicEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pQC
		this._0024pQC(_1);
	}

	public IPropertiesGet _0024PQC(ActorSkillBase _1)
	{
		PropertiesCalculater obj = m_owner._0024FfC()._0024ppC() as PropertiesCalculater;
		obj._0024Lw(_0024nL);
		obj._0024Lw(_1);
		return obj;
	}

	public bool _0024zX()
	{
		throw new NotImplementedException();
	}

	public PropertiesCache _0024ZX()
	{
		throw new NotImplementedException();
	}
}
