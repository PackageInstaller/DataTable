using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class AttackAndBounceFlyingObjectHit : IActorSkillProxy
{
	private int _0024kp = 1;

	private int _0024Kp;

	private int _0024lp;

	private int _0024Lp;

	private int _0024mp;

	private int _0024Mp;

	private int _0024np;

	private int _0024Np;

	private int _0024op;

	private int _0024Op;

	private int _0024pp;

	private readonly BattleActorBase _0024Pp;

	private readonly BattleActorChar _0024qp;

	private readonly ISkillEnv _0024Qp;

	private ActorSkillNonNormalAttackBase _0024rp;

	private List<BattleActorBase> _0024Rp = new List<BattleActorBase>();

	private int _0024sp;

	private bool _0024Sp;

	private bool _0024tp;

	public AttackAndBounceFlyingObjectHit(List<int> _1, BattleActorBase _1)
	{
		_0024kp = _1.get_Item(0);
		_0024Kp = _1.get_Item(1);
		_0024lp = _1.get_Item(2);
		_0024Lp = _1.get_Item(3);
		_0024mp = _1.get_Item(4);
		_0024Mp = _1.get_Item(5);
		if (_1.Count > 6)
		{
			_0024np = _1.get_Item(6);
		}
		if (_1.Count > 7)
		{
			_0024Np = _1.get_Item(7);
		}
		if (_1.Count > 8)
		{
			_0024op = _1.get_Item(8);
		}
		if (_1.Count > 9)
		{
			_0024Op = _1.get_Item(9);
		}
		if (_1.Count > 10)
		{
			_0024pp = _1.get_Item(10);
		}
		_0024Pp = _1;
		_0024qp = _0024Pp as BattleActorChar;
		IBattleActorCompOwner battleActorCompOwner = _0024Pp;
		if (battleActorCompOwner != null)
		{
			_0024Qp = battleActorCompOwner._0024usC();
		}
	}

	private void _0024QTC(AttackInfo _1)
	{
		if (_0024tp)
		{
			_0024rp._0024ztC(_1);
		}
		_0024bGA();
		int num = _0024zgA();
		int num2 = 0;
		_0024Pp._0024Cab();
		_0024ZgA(2);
		foreach (BattleActorBase item in _0024ygA())
		{
			if (!item._0024MFC())
			{
				_0024Pp._0024Cab();
				_0024AGA(item);
				_0024rp._0024bTC(_0024Pp, item, out var _2, out var _3);
				_1._0024VyA(item, _2, _3);
				_0024Pp._0024kgC()._0024RyA(_2);
				_0024Pp._0024Cab();
				_0024cGA(item);
				_0024BGA(item);
				if (++num2 >= num)
				{
					break;
				}
			}
		}
		_0024aGA(2);
	}

	void IActorSkillProxy._0024euC(AttackInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QTC
		this._0024QTC(_1);
	}

	private bool _0024rTC()
	{
		return false;
	}

	bool IActorSkillProxy._0024EuC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rTC
		return this._0024rTC();
	}

	private void _0024RTC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
	}

	void IActorSkillProxy._0024fuC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RTC
		this._0024RTC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024sTC()
	{
		if (_0024sp == 0)
		{
			return _0024rp._0024XsC();
		}
		return _0024sp;
	}

	public void _0024STC(int _1)
	{
		_0024sp = _1;
	}

	public void _0024tTC(bool _1)
	{
		_0024Sp = _1;
	}

	public bool _0024TTC()
	{
		return _0024Sp;
	}

	public void _0024XgA(ActorSkillNonNormalAttackBase _1, List<BattleActorBase> _1, bool _1)
	{
		_0024rp = _1;
		_0024Rp = _1;
		_0024tp = _1;
	}

	protected List<BattleActorBase> _0024ygA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024Rp)
		{
			if (item != null && !item._0024MFC())
			{
				for (int i = 0; i < _0024mp; i++)
				{
					list.Add(item);
				}
			}
		}
		list.FisherYatesShuffle(_0024Qp._0024gQC()._0024ied());
		return list;
	}

	protected IEnumerable<BattleActorBase> _0024YgA()
	{
		if (_0024pp < 0)
		{
			return _0024Qp._0024gQC()._0024qUC();
		}
		return _0024Rp;
	}

	protected int _0024zgA()
	{
		int num = 0;
		if (_0024Kp > 0)
		{
			foreach (BattleActorBase item in _0024YgA())
			{
				if (ActorBufTargetFilter._0024vT(_0024Pp, item, _0024Kp, null, false))
				{
					num++;
				}
			}
		}
		int num2 = _0024kp + num * _0024lp;
		if (_0024Lp == 0)
		{
			return num2;
		}
		return Math.Min(num2, _0024Lp);
	}

	private void _0024ZgA(int _1)
	{
		ActionProcessSkillStageBegin actionProcessSkillStageBegin = ProcessFactory._0024QZA<ActionProcessSkillStageBegin>(ProcessType.ProcessType_SkillStageBegin);
		actionProcessSkillStageBegin.m_owner = _0024Pp;
		actionProcessSkillStageBegin.m_skillId = _0024sTC();
		actionProcessSkillStageBegin.m_stage = _1;
		_0024Qp._0024cuC(actionProcessSkillStageBegin);
	}

	private void _0024aGA(int _1)
	{
		ActionProcessSkillStageEnd actionProcessSkillStageEnd = ProcessFactory._0024QZA<ActionProcessSkillStageEnd>(ProcessType.ProcessType_SkillStageEnd);
		actionProcessSkillStageEnd.m_owner = _0024Pp;
		actionProcessSkillStageEnd.m_skillId = _0024sTC();
		actionProcessSkillStageEnd.m_stage = _1;
		_0024Qp._0024cuC(actionProcessSkillStageEnd);
	}

	private void _0024AGA(BattleActorBase _1)
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024QZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = _0024Pp;
		actionProcessCastSkill.m_skillId = _0024sTC();
		actionProcessCastSkill._0024mZA(_1._0024AFC());
		_0024Qp._0024cuC(actionProcessCastSkill);
	}

	protected void _0024bGA()
	{
		if (_0024Mp > 0)
		{
			_0024qp._0024EGC(_0024Mp, 1, -1, BufSrcType.SkillAttach, _0024qp, _0024rp, null, null);
		}
	}

	protected void _0024BGA(BattleActorBase _1)
	{
		if (_1 != null && !_1._0024MFC())
		{
			if (_0024np > 0)
			{
				_0024qp._0024EGC(_0024np, 1, -1, BufSrcType.SkillAttach, _0024qp, _0024rp, null, null);
			}
			if (_0024Np > 0)
			{
				_1._0024EGC(_0024Np, 1, -1, BufSrcType.SkillAttach, _0024qp, _0024rp, null, null);
			}
		}
	}

	protected void _0024cGA(BattleActorBase _1)
	{
		if (_1 != null && !_1._0024MFC() && _0024Op > 0 && _0024op > 0)
		{
			_1._0024qGC(_0024Op, _0024op, _1: true);
		}
	}
}
