using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttackBase : ActorSkillNormalAttackBase
{
	public sealed class ActorSkillCooperateAttack
	{
		private readonly ActorSkillNonNormalAttackBase _0024QO;

		public ActorSkillCooperateAttack(ActorSkillNonNormalAttackBase _1)
		{
			_0024QO = _1;
		}

		public ActionProcessAttackBase _0024kFA(BattleActorChar _1, List<int> _1)
		{
			_0024QO._0024kSC(_1: true);
			_0024QO.m_skillPipeTargetList.Clear();
			_0024QO.m_skillPipeTargetList.Add(_1);
			_0024QO._0024FSC(_1._0024SFC(), _1: false, _1);
			return (ActionProcessAttackBase)_0024QO._0024cTC();
		}

		public AttackInfo _0024KFA()
		{
			return _0024QO._0024rDA();
		}
	}

	protected ActionProcessAttackBase m_castProcess;

	public ActorSkillNonNormalAttackBase(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024LSC()
	{
		return false;
	}

	public override int _0024qSC()
	{
		if (m_castProcess != null)
		{
			return m_castProcess.m_id;
		}
		return base._0024qSC();
	}

	protected override void _0024RSC()
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024keA(AttackStage.NormalAttackStage_First);
		m_owner._0024iab(m_owner, _1);
		_0024juC();
		if (!_1)
		{
			_0024BTC();
		}
		_0024GFA();
		AttackInfo attackInfo = new AttackInfo();
		BattleActorBase battleActorBase = (attackInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_owner));
		attackInfo.m_srcSkill = this;
		_0024aTC(attackInfo);
		if (_0024chA(battleActorBase))
		{
			_0024sDA(attackInfo);
			m_owner._0024kgC()._0024syA(attackInfo);
		}
		else
		{
			m_owner._0024kgC()._0024OyA(attackInfo);
			m_owner._0024kgC()._0024SyA(attackInfo);
		}
		_0024kuC();
		_0024hFA();
		_0024ySC(0, 0);
		_0024KeA();
		m_owner._0024Iab(m_owner);
		_0024EeA();
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_castProcess = null;
	}

	public void _0024FFA(BattleActorBase _1, out int _1, out int _1)
	{
		m_env._0024gQC()._0024qfd(_1: true);
		try
		{
			_1 = 0;
			_1 = 0;
			_0024MhA(_1, _1: false, _1: true, _1: false, _1: false, _1: true, out var _2, out var _3);
			if (_2 != null)
			{
				_1 += _2.AllDamage;
			}
			if (_3 != null)
			{
				_1 += _3.m_heal;
			}
		}
		finally
		{
			m_env._0024gQC()._0024qfd(_1: false);
		}
	}

	private bool _0024gFA()
	{
		if (m_conf.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithTridentDamageShare || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalAttachBuf2TargetWithLinerChangeLevel || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithDistanceDampedDamage || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterInEffectTargets || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalAttackAndBounceFlyingObjectHit || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_CoverGroundBuffNonNormal)
		{
			return true;
		}
		return false;
	}

	protected void _0024GFA()
	{
		if (!_0024gFA() && m_conf.FuncParams.Count >= 3 && m_conf.FuncParams.get_Item(1) == 0)
		{
			_0024HFA();
		}
	}

	protected void _0024hFA()
	{
		if (!_0024gFA() && m_conf.FuncParams.Count >= 3 && m_conf.FuncParams.get_Item(1) != 0)
		{
			_0024HFA();
		}
	}

	private void _0024HFA()
	{
		if (m_conf.FuncParams.Count < 3)
		{
			return;
		}
		int num = m_conf.FuncParams.get_Item(0);
		if (num < 0)
		{
			return;
		}
		if (m_conf.FuncParams.get_Item(2) == 0)
		{
			if (m_charOwner != null && !m_charOwner._0024MFC())
			{
				m_charOwner._0024EGC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
			return;
		}
		foreach (BattleActorChar item in _0024ATC())
		{
			if (item != null && !item._0024MFC())
			{
				item._0024EGC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}

	protected virtual IEnumerable<BattleActorBase> _0024ATC()
	{
		return m_skillPipeTargetList;
	}

	protected virtual void _0024aTC(AttackInfo _1)
	{
		if (m_skillProxy != null)
		{
			m_skillProxy._0024euC(_1);
		}
		else
		{
			_0024ztC(_1);
		}
	}

	public virtual void _0024ztC(AttackInfo _1)
	{
		_0024iFA(_1, m_skillPipeTargetList);
	}

	protected void _0024iFA(AttackInfo _1, List<BattleActorBase> _1)
	{
		_0024IFA(_1, _1);
		_0024jFA(_1, _1);
	}

	protected void _0024IFA(AttackInfo _1, List<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC() && item.MasterID > 0)
			{
				_0024bTC(m_owner, item, out var _2, out var _3);
				_1._0024VyA(item, _2, _3);
				m_owner._0024kgC()._0024RyA(_2);
			}
		}
	}

	protected void _0024jFA(AttackInfo _1, List<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC() && item.MasterID <= 0)
			{
				_0024bTC(m_owner, item, out var _2, out var _3);
				_1._0024VyA(item, _2, _3);
				m_owner._0024kgC()._0024RyA(_2);
			}
		}
	}

	public virtual void _0024bTC(BattleActorBase _1, BattleActorBase _1, out DamageInfo _1, out HealInfo _1)
	{
		int num = _0024cTC()?.m_id ?? 0;
		int num2 = 0;
		_0024JuC(_1, 0, 0, out _1, out _1, AttackStage.NormalAttackStage_First, num, num2);
	}

	protected virtual ActionProcessAttackBase _0024TtC()
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024QZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = m_owner;
		m_castProcess = actionProcessCastSkill;
		m_castProcess.m_skillId = _0024XsC();
		m_castProcess.m_changeedSign = m_changeedSkillSign;
		m_castProcess.m_centerGridForSeveralAoeSkill = m_centerGridForSeveralAoeSkill;
		m_castProcess.m_centerEfxGridForSeveralAoeSkill = m_centerEfxGridForSeveralAoeSkill;
		m_castProcess.m_lookAtTargetGrid = m_lookAtTargetGrid;
		m_env._0024cuC(m_castProcess);
		return m_castProcess;
	}

	protected virtual void _0024BTC()
	{
		if (m_skillProxy != null && m_skillProxy._0024EuC())
		{
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = ((m_castProcess != null) ? m_castProcess : _0024TtC());
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024mZA(skillPipeTarget._0024AFC());
		}
	}

	protected virtual ActionProcess _0024cTC()
	{
		return m_castProcess;
	}

	protected void _0024JFA(BattleActorBase _1, SkillFuncType _1, int _1, bool _1, bool _1)
	{
		IBattleActorCompSkillEnv battleActorCompSkillEnv = ((IBattleActorCharCompOwner)_1)._0024usC();
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_SkillAttack, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0);
		battleActorCompSkillEnv._0024DuC(logicEventDefault);
	}
}
