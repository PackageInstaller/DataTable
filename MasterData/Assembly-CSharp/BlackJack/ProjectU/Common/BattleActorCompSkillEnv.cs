using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkillEnv : BattleActorCompBase, IBattleActorCompSkillEnv, ISkillEnv, IBattleActorComp, ICommonActorComp
{
	private IBattleActorBufContainer _0024ML;

	private IBattleActorCompEventPipe _0024nL;

	private IPropertiesProvider _0024NL;

	private IBattleActorCompSkill _0024oL;

	public BattleActorCompSkillEnv(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024oL = m_owner._0024ttC();
		if (m_owner is BattleActorChar)
		{
			_0024ML = (m_owner as IBattleActorCharCompOwner)._0024stC();
		}
		_0024nL = m_owner._0024ptC();
		_0024NL = m_owner._0024qtC();
		return true;
	}

	public IBattleActorEnv _0024ERC()
	{
		return m_owner._0024OtC();
	}

	private bool _0024fRC(BattleActorBase p1)
	{
		return _0024ay(p1);
	}

	bool ISkillEnv._0024wUC(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fRC
		return this._0024fRC(p1);
	}

	private bool _0024ay(BattleActorBase p1)
	{
		BattleTeamType p2 = m_compBasicCtx._0024BGC();
		BattleTeamType p3 = p1._0024BGC();
		return BattleTeamTypeRelationship._0024BYA(p2, p3);
	}

	private bool _0024FRC(BattleActorBase p1)
	{
		return _0024Ay(p1);
	}

	bool ISkillEnv._0024WUC(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FRC
		return this._0024FRC(p1);
	}

	private bool _0024Ay(BattleActorBase p1)
	{
		BattleTeamType p2 = m_compBasicCtx._0024BGC();
		BattleTeamType p3 = p1._0024BGC();
		return !BattleTeamTypeRelationship._0024BYA(p2, p3);
	}

	private bool _0024gRC(BattleActorBase p1)
	{
		return p1._0024VgC() != BattleActorType.Invalid;
	}

	bool ISkillEnv._0024xUC(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gRC
		return this._0024gRC(p1);
	}

	private void _0024GRC(IEnumerator p1)
	{
		m_owner._0024OtC()._0024rgd(p1);
	}

	void ISkillEnv._0024XUC(IEnumerator p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GRC
		this._0024GRC(p1);
	}

	private List<ActorBufBase> _0024hRC(BufFuncType p1)
	{
		if (_0024ML == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return _0024ML._0024NhC(p1);
	}

	List<ActorBufBase> ISkillEnv._0024yUC(BufFuncType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hRC
		return this._0024hRC(p1);
	}

	private List<ActorBufBase> _0024HRC()
	{
		if (_0024ML == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return _0024ML._0024LhC();
	}

	List<ActorBufBase> ISkillEnv._0024YUC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HRC
		return this._0024HRC();
	}

	private ActorSkillBase _0024iRC(int p1)
	{
		return _0024oL._0024piC(p1);
	}

	ActorSkillBase ISkillEnv._0024zUC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iRC
		return this._0024iRC(p1);
	}

	private BattleGrid _0024IRC(Grid2D p1)
	{
		return m_owner._0024OtC()._0024vFd(p1);
	}

	BattleGrid ISkillEnv._0024ZUC(Grid2D p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IRC
		return this._0024IRC(p1);
	}

	private BattleGrid _0024jRC(int p1, int p2)
	{
		return m_owner._0024OtC()._0024eaC(p1, p2);
	}

	BattleGrid ISkillEnv._0024avC(int p1, int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jRC
		return this._0024jRC(p1, p2);
	}

	public BattleGrid[,] _0024JRC()
	{
		return m_compMap._0024XEC();
	}

	private BattleActorChar _0024kRC()
	{
		return m_owner as BattleActorChar;
	}

	BattleActorChar ISkillEnv._0024AvC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kRC
		return this._0024kRC();
	}

	private BattleActorBase _0024KRC()
	{
		return m_owner as BattleActorBase;
	}

	BattleActorBase ISkillEnv._0024bvC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KRC
		return this._0024KRC();
	}

	private ListUsePool<BattleGrid> _0024lRC(BattleGrid p1, SkillFormType p2, BattleDir? p3, bool p4, bool p5, int p6)
	{
		IBattleActorEnv p7 = m_owner._0024OtC();
		if (p4 && _0024by(p2))
		{
			p1 = m_owner._0024QtC()._0024oGC();
			p5 = true;
		}
		return SkillFormHelper._0024Dy(p7, p1, p2, p3, p4, p5, p6);
	}

	ListUsePool<BattleGrid> ISkillEnv._0024BvC(BattleGrid p1, SkillFormType p2, BattleDir? p3, bool p4, bool p5, int p6)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lRC
		return this._0024lRC(p1, p2, p3, p4, p5, p6);
	}

	private bool _0024by(SkillFormType p1)
	{
		if (p1 != SkillFormType.SkillFormType_FanShaped1 && p1 != SkillFormType.SkillFormType_FanShaped2 && p1 != SkillFormType.SkillFormType_FanShaped3 && p1 != SkillFormType.SkillFormType_FanShaped4 && p1 != SkillFormType.SkillFormType_FanShaped5 && p1 != SkillFormType.SkillFormType_FanShaped6 && p1 != SkillFormType.SkillFormType_FanShaped7 && p1 != SkillFormType.SkillFormType_FanShaped8 && p1 != SkillFormType.SkillFormType_FanShaped9 && p1 != SkillFormType.SkillFormType_FanShaped10 && p1 != SkillFormType.SkillFormType_FanShaped11)
		{
			return p1 == SkillFormType.SkillFormType_FanShaped12;
		}
		return true;
	}

	private ListUsePool<BattleGrid> _0024LRC(BattleGrid p1, SkillFormType p2, BattleDir? p3)
	{
		return SkillFormHelper._0024ey(m_owner._0024OtC(), p1, p2, p3);
	}

	ListUsePool<BattleGrid> ISkillEnv._0024cvC(BattleGrid p1, SkillFormType p2, BattleDir? p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LRC
		return this._0024LRC(p1, p2, p3);
	}

	private void _0024mRC(ActionProcess p1)
	{
		m_env._0024uEC(p1);
	}

	void ISkillEnv._0024CvC(ActionProcess p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mRC
		this._0024mRC(p1);
	}

	private void _0024MRC(IEnumerable<ActionProcess> p1)
	{
		foreach (ActionProcess item in p1)
		{
			m_env._0024uEC(item);
		}
	}

	void ISkillEnv._0024dvC(IEnumerable<ActionProcess> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MRC
		this._0024MRC(p1);
	}

	private void _0024nRC()
	{
		m_env._0024mfd();
	}

	void ISkillEnv._0024DvC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nRC
		this._0024nRC();
	}

	private void _0024NRC(LogicEvent p1)
	{
		_0024nL._0024NGC(p1);
	}

	void ISkillEnv._0024evC(LogicEvent p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NRC
		this._0024NRC(p1);
	}

	public IPropertiesGet _0024oRC(ActorSkillBase p1)
	{
		PropertiesCalculater obj = m_owner._0024bgC()._0024NqC() as PropertiesCalculater;
		obj._0024nw(_0024NL);
		obj._0024nw(p1);
		return obj;
	}

	public bool _0024By()
	{
		throw new NotImplementedException();
	}

	public PropertiesCache _0024cy()
	{
		throw new NotImplementedException();
	}
}
