using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class AttackAndBounceFlyingObjectHit : IActorSkillProxy
{
	private int _0024Pp = 1;

	private int _0024qp;

	private int _0024Qp;

	private int _0024rp;

	private int _0024Rp;

	private int _0024sp;

	private int _0024Sp;

	private int _0024tp;

	private int _0024Tp;

	private int _0024up;

	private int _0024Up;

	private readonly BattleActorBase _0024vp;

	private readonly BattleActorChar _0024Vp;

	private readonly ISkillEnv _0024wp;

	private ActorSkillNonNormalAttackBase _0024Wp;

	private List<BattleActorBase> _0024xp = new List<BattleActorBase>();

	private int _0024Xp;

	private bool _0024yp;

	private bool _0024Yp;

	public AttackAndBounceFlyingObjectHit(List<int> _1, BattleActorBase _1)
	{
		_0024Pp = _1.get_Item(0);
		_0024qp = _1.get_Item(1);
		_0024Qp = _1.get_Item(2);
		_0024rp = _1.get_Item(3);
		_0024Rp = _1.get_Item(4);
		_0024sp = _1.get_Item(5);
		if (_1.Count > 6)
		{
			_0024Sp = _1.get_Item(6);
		}
		if (_1.Count > 7)
		{
			_0024tp = _1.get_Item(7);
		}
		if (_1.Count > 8)
		{
			_0024Tp = _1.get_Item(8);
		}
		if (_1.Count > 9)
		{
			_0024up = _1.get_Item(9);
		}
		if (_1.Count > 10)
		{
			_0024Up = _1.get_Item(10);
		}
		_0024vp = _1;
		_0024Vp = _0024vp as BattleActorChar;
		IBattleActorCompOwner battleActorCompOwner = _0024vp;
		if (battleActorCompOwner != null)
		{
			_0024wp = battleActorCompOwner._0024xNC();
		}
	}

	private void _0024upC(AttackInfo _1)
	{
		if (_0024Yp)
		{
			_0024Wp._0024CpC(_1);
		}
		_0024eGA();
		int num = _0024cGA();
		int num2 = 0;
		_0024vp._0024bab();
		_0024CGA(2);
		foreach (BattleActorBase item in _0024bGA())
		{
			if (!item._0024QbC())
			{
				_0024vp._0024bab();
				_0024DGA(item);
				_0024Wp._0024EpC(_0024vp, item, out var _2, out var _3);
				_1._0024uyA(item, _2, _3);
				_0024vp._0024OBC()._0024qyA(_2);
				_0024vp._0024bab();
				_0024fGA(item);
				_0024EGA(item);
				if (++num2 >= num)
				{
					break;
				}
			}
		}
		_0024dGA(2);
	}

	void IActorSkillProxy._0024HPC(AttackInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $upC
		this._0024upC(_1);
	}

	private bool _0024UpC()
	{
		return false;
	}

	bool IActorSkillProxy._0024iPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UpC
		return this._0024UpC();
	}

	private void _0024vpC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
	}

	void IActorSkillProxy._0024IPC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vpC
		this._0024vpC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024VpC()
	{
		if (_0024Xp == 0)
		{
			return _0024Wp._0024AoC();
		}
		return _0024Xp;
	}

	public void _0024wpC(int _1)
	{
		_0024Xp = _1;
	}

	public void _0024WpC(bool _1)
	{
		_0024yp = _1;
	}

	public bool _0024xpC()
	{
		return _0024yp;
	}

	public void _0024AGA(ActorSkillNonNormalAttackBase _1, List<BattleActorBase> _1, bool _1)
	{
		_0024Wp = _1;
		_0024xp = _1;
		_0024Yp = _1;
	}

	protected List<BattleActorBase> _0024bGA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024xp)
		{
			if (item != null && !item._0024QbC())
			{
				for (int i = 0; i < _0024Rp; i++)
				{
					list.Add(item);
				}
			}
		}
		list.FisherYatesShuffle(_0024wp._0024JmC()._0024gZC());
		return list;
	}

	protected IEnumerable<BattleActorBase> _0024BGA()
	{
		if (_0024Up < 0)
		{
			return _0024wp._0024JmC()._0024NqC();
		}
		return _0024xp;
	}

	protected int _0024cGA()
	{
		int num = 0;
		if (_0024qp > 0)
		{
			foreach (BattleActorBase item in _0024BGA())
			{
				if (ActorBufTargetFilter._0024VT(_0024vp, item, _0024qp, null, false))
				{
					num++;
				}
			}
		}
		int num2 = _0024Pp + num * _0024Qp;
		if (_0024rp == 0)
		{
			return num2;
		}
		return Math.Min(num2, _0024rp);
	}

	private void _0024CGA(int _1)
	{
		ActionProcessSkillStageBegin actionProcessSkillStageBegin = ProcessFactory._0024pZA<ActionProcessSkillStageBegin>(ProcessType.ProcessType_SkillStageBegin);
		actionProcessSkillStageBegin.m_owner = _0024vp;
		actionProcessSkillStageBegin.m_skillId = _0024VpC();
		actionProcessSkillStageBegin.m_stage = _1;
		_0024wp._0024FPC(actionProcessSkillStageBegin);
	}

	private void _0024dGA(int _1)
	{
		ActionProcessSkillStageEnd actionProcessSkillStageEnd = ProcessFactory._0024pZA<ActionProcessSkillStageEnd>(ProcessType.ProcessType_SkillStageEnd);
		actionProcessSkillStageEnd.m_owner = _0024vp;
		actionProcessSkillStageEnd.m_skillId = _0024VpC();
		actionProcessSkillStageEnd.m_stage = _1;
		_0024wp._0024FPC(actionProcessSkillStageEnd);
	}

	private void _0024DGA(BattleActorBase _1)
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024pZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = _0024vp;
		actionProcessCastSkill.m_skillId = _0024VpC();
		actionProcessCastSkill._0024KZA(_1._0024EbC());
		_0024wp._0024FPC(actionProcessCastSkill);
	}

	protected void _0024eGA()
	{
		if (_0024sp > 0)
		{
			_0024Vp._0024jcC(_0024sp, 1, -1, BufSrcType.SkillAttach, _0024Vp, _0024Wp, null, null);
		}
	}

	protected void _0024EGA(BattleActorBase _1)
	{
		if (_1 != null && !_1._0024QbC())
		{
			if (_0024Sp > 0)
			{
				_0024Vp._0024jcC(_0024Sp, 1, -1, BufSrcType.SkillAttach, _0024Vp, _0024Wp, null, null);
			}
			if (_0024tp > 0)
			{
				_1._0024jcC(_0024tp, 1, -1, BufSrcType.SkillAttach, _0024Vp, _0024Wp, null, null);
			}
		}
	}

	protected void _0024fGA(BattleActorBase _1)
	{
		if (_1 != null && !_1._0024QbC() && _0024up > 0 && _0024Tp > 0)
		{
			_1._0024UcC(_0024up, _0024Tp, _1: true);
		}
	}
}
