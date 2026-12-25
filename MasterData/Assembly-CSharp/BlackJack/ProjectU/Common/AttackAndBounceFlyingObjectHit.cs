using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class AttackAndBounceFlyingObjectHit : IActorSkillProxy
{
	private int _0024up = 1;

	private int _0024Up;

	private int _0024vp;

	private int _0024Vp;

	private int _0024wp;

	private int _0024Wp;

	private int _0024xp;

	private int _0024Xp;

	private int _0024yp;

	private int _0024Yp;

	private int _0024zp;

	private readonly BattleActorBase _0024Zp;

	private readonly BattleActorChar _0024aP;

	private readonly ISkillEnv _0024AP;

	private ActorSkillNonNormalAttackBase _0024bP;

	private List<BattleActorBase> _0024BP = new List<BattleActorBase>();

	private int _0024cP;

	private bool _0024CP;

	private bool _0024dP;

	public AttackAndBounceFlyingObjectHit(List<int> p1, BattleActorBase p2)
	{
		_0024up = p1.get_Item(0);
		_0024Up = p1.get_Item(1);
		_0024vp = p1.get_Item(2);
		_0024Vp = p1.get_Item(3);
		_0024wp = p1.get_Item(4);
		_0024Wp = p1.get_Item(5);
		if (p1.Count > 6)
		{
			_0024xp = p1.get_Item(6);
		}
		if (p1.Count > 7)
		{
			_0024Xp = p1.get_Item(7);
		}
		if (p1.Count > 8)
		{
			_0024yp = p1.get_Item(8);
		}
		if (p1.Count > 9)
		{
			_0024Yp = p1.get_Item(9);
		}
		if (p1.Count > 10)
		{
			_0024zp = p1.get_Item(10);
		}
		_0024Zp = p2;
		_0024aP = _0024Zp as BattleActorChar;
		IBattleActorCompOwner battleActorCompOwner = _0024Zp;
		if (battleActorCompOwner != null)
		{
			_0024AP = battleActorCompOwner._0024StC();
		}
	}

	private void _0024rUC(AttackInfo p1)
	{
		if (_0024dP)
		{
			_0024bP._0024zuC(p1);
		}
		_0024PGA();
		int num = _0024NGA();
		int num2 = 0;
		_0024Zp._0024hAb();
		_0024oGA(2);
		foreach (BattleActorBase item in _0024MGA())
		{
			if (!item._0024iGC())
			{
				_0024Zp._0024hAb();
				_0024pGA(item);
				_0024bP._0024bUC(_0024Zp, item, out var p2, out var p3);
				p1._0024PYA(item, p2, p3);
				_0024Zp._0024ghC()._0024LYA(p2);
				_0024Zp._0024hAb();
				_0024QGA(item);
				_0024qGA(item);
				if (++num2 >= num)
				{
					break;
				}
			}
		}
		_0024OGA(2);
	}

	void IActorSkillProxy._0024EvC(AttackInfo p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rUC
		this._0024rUC(p1);
	}

	private bool _0024RUC()
	{
		return false;
	}

	bool IActorSkillProxy._0024fvC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RUC
		return this._0024RUC();
	}

	private void _0024sUC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, DamageInfo p6, HealInfo p7)
	{
	}

	void IActorSkillProxy._0024FvC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, DamageInfo p6, HealInfo p7)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sUC
		this._0024sUC(p1, p2, p3, p4, p5, p6, p7);
	}

	public int _0024SUC()
	{
		if (_0024cP == 0)
		{
			return _0024bP._0024wtC();
		}
		return _0024cP;
	}

	public void _0024tUC(int p1)
	{
		_0024cP = p1;
	}

	public void _0024TUC(bool p1)
	{
		_0024CP = p1;
	}

	public bool _0024uUC()
	{
		return _0024CP;
	}

	public void _0024mGA(ActorSkillNonNormalAttackBase p1, List<BattleActorBase> p2, bool p3)
	{
		_0024bP = p1;
		_0024BP = p2;
		_0024dP = p3;
	}

	protected List<BattleActorBase> _0024MGA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024BP)
		{
			if (item != null && !item._0024iGC())
			{
				for (int i = 0; i < _0024wp; i++)
				{
					list.Add(item);
				}
			}
		}
		list.FisherYatesShuffle(_0024AP._0024ERC()._0024kfd());
		return list;
	}

	protected IEnumerable<BattleActorBase> _0024nGA()
	{
		if (_0024zp < 0)
		{
			return _0024AP._0024ERC()._0024QVC();
		}
		return _0024BP;
	}

	protected int _0024NGA()
	{
		int num = 0;
		if (_0024Up > 0)
		{
			foreach (BattleActorBase item in _0024nGA())
			{
				if (ActorBufTargetFilter._0024vx(_0024Zp, item, _0024Up, null, p5: false))
				{
					num++;
				}
			}
		}
		int num2 = _0024up + num * _0024vp;
		if (_0024Vp == 0)
		{
			return num2;
		}
		return Math.Min(num2, _0024Vp);
	}

	private void _0024oGA(int p1)
	{
		ActionProcessSkillStageBegin actionProcessSkillStageBegin = ProcessFactory._0024vab<ActionProcessSkillStageBegin>(ProcessType.ProcessType_SkillStageBegin);
		actionProcessSkillStageBegin.m_owner = _0024Zp;
		actionProcessSkillStageBegin.m_skillId = _0024SUC();
		actionProcessSkillStageBegin.m_stage = p1;
		_0024AP._0024CvC(actionProcessSkillStageBegin);
	}

	private void _0024OGA(int p1)
	{
		ActionProcessSkillStageEnd actionProcessSkillStageEnd = ProcessFactory._0024vab<ActionProcessSkillStageEnd>(ProcessType.ProcessType_SkillStageEnd);
		actionProcessSkillStageEnd.m_owner = _0024Zp;
		actionProcessSkillStageEnd.m_skillId = _0024SUC();
		actionProcessSkillStageEnd.m_stage = p1;
		_0024AP._0024CvC(actionProcessSkillStageEnd);
	}

	private void _0024pGA(BattleActorBase p1)
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024vab<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = _0024Zp;
		actionProcessCastSkill.m_skillId = _0024SUC();
		actionProcessCastSkill._0024Qab(p1._0024wgC());
		_0024AP._0024CvC(actionProcessCastSkill);
	}

	protected void _0024PGA()
	{
		if (_0024Wp > 0)
		{
			_0024aP._0024AHC(_0024Wp, 1, -1, BufSrcType.SkillAttach, _0024aP, _0024bP, null, null);
		}
	}

	protected void _0024qGA(BattleActorBase p1)
	{
		if (p1 != null && !p1._0024iGC())
		{
			if (_0024xp > 0)
			{
				_0024aP._0024AHC(_0024xp, 1, -1, BufSrcType.SkillAttach, _0024aP, _0024bP, null, null);
			}
			if (_0024Xp > 0)
			{
				p1._0024AHC(_0024Xp, 1, -1, BufSrcType.SkillAttach, _0024aP, _0024bP, null, null);
			}
		}
	}

	protected void _0024QGA(BattleActorBase p1)
	{
		if (p1 != null && !p1._0024iGC() && _0024Yp > 0 && _0024yp > 0)
		{
			p1._0024mHC(_0024Yp, _0024yp, p3: true);
		}
	}
}
