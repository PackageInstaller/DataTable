using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttackBase : ActorSkillNormalAttackBase
{
	public sealed class ActorSkillCooperateAttack
	{
		private readonly ActorSkillNonNormalAttackBase _0024wO;

		public ActorSkillCooperateAttack(ActorSkillNonNormalAttackBase _1)
		{
			_0024wO = _1;
		}

		public ActionProcessAttackBase _0024mFA(BattleActorChar _1, List<int> _1)
		{
			_0024wO._0024noC(_1: true);
			_0024wO.m_skillPipeTargetList.Clear();
			_0024wO.m_skillPipeTargetList.Add(_1);
			_0024wO._0024IoC(_1._0024WbC(), _1: false, _1);
			return (ActionProcessAttackBase)_0024wO._0024FpC();
		}

		public AttackInfo _0024MFA()
		{
			return _0024wO._0024tDA();
		}
	}

	protected ActionProcessAttackBase m_castProcess;

	public ActorSkillNonNormalAttackBase(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024OoC()
	{
		return false;
	}

	public override int _0024toC()
	{
		if (m_castProcess != null)
		{
			return m_castProcess.m_id;
		}
		return base._0024toC();
	}

	protected override void _0024UoC()
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024meA(AttackStage.NormalAttackStage_First);
		m_owner._0024Gab(m_owner, _1);
		_0024LPC();
		if (!_1)
		{
			_0024fpC();
		}
		_0024IFA();
		AttackInfo attackInfo = new AttackInfo();
		BattleActorBase battleActorBase = (attackInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_owner));
		attackInfo.m_srcSkill = this;
		_0024DpC(attackInfo);
		if (_0024fhA(battleActorBase))
		{
			_0024uDA(attackInfo);
			m_owner._0024OBC()._0024QyA(attackInfo);
		}
		else
		{
			m_owner._0024OBC()._0024nyA(attackInfo);
			m_owner._0024OBC()._0024ryA(attackInfo);
		}
		_0024MPC();
		_0024jFA();
		_0024BOC(0, 0);
		_0024MeA();
		m_owner._0024hab(m_owner);
		_0024GeA();
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_castProcess = null;
	}

	public void _0024HFA(BattleActorBase _1, out int _1, out int _1)
	{
		m_env._0024JmC()._0024oAd(_1: true);
		try
		{
			_1 = 0;
			_1 = 0;
			_0024PhA(_1, _1: false, _1: true, _1: false, _1: false, _1: true, out var _2, out var _3);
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
			m_env._0024JmC()._0024oAd(_1: false);
		}
	}

	private bool _0024iFA()
	{
		if (m_conf.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithTridentDamageShare || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalAttachBuf2TargetWithLinerChangeLevel || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithDistanceDampedDamage || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterInEffectTargets || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalAttackAndBounceFlyingObjectHit || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_CoverGroundBuffNonNormal)
		{
			return true;
		}
		return false;
	}

	protected void _0024IFA()
	{
		if (!_0024iFA() && m_conf.FuncParams.Count >= 3 && m_conf.FuncParams.get_Item(1) == 0)
		{
			_0024JFA();
		}
	}

	protected void _0024jFA()
	{
		if (!_0024iFA() && m_conf.FuncParams.Count >= 3 && m_conf.FuncParams.get_Item(1) != 0)
		{
			_0024JFA();
		}
	}

	private void _0024JFA()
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
			if (m_charOwner != null && !m_charOwner._0024QbC())
			{
				m_charOwner._0024jcC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
			return;
		}
		foreach (BattleActorChar item in _0024epC())
		{
			if (item != null && !item._0024QbC())
			{
				item._0024jcC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}

	protected virtual IEnumerable<BattleActorBase> _0024epC()
	{
		return m_skillPipeTargetList;
	}

	protected virtual void _0024DpC(AttackInfo _1)
	{
		if (m_skillProxy != null)
		{
			m_skillProxy._0024HPC(_1);
		}
		else
		{
			_0024CpC(_1);
		}
	}

	public virtual void _0024CpC(AttackInfo _1)
	{
		_0024kFA(_1, m_skillPipeTargetList);
	}

	protected void _0024kFA(AttackInfo _1, List<BattleActorBase> _1)
	{
		_0024KFA(_1, _1);
		_0024lFA(_1, _1);
	}

	protected void _0024KFA(AttackInfo _1, List<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC() && item.MasterID > 0)
			{
				_0024EpC(m_owner, item, out var _2, out var _3);
				_1._0024uyA(item, _2, _3);
				m_owner._0024OBC()._0024qyA(_2);
			}
		}
	}

	protected void _0024lFA(AttackInfo _1, List<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC() && item.MasterID <= 0)
			{
				_0024EpC(m_owner, item, out var _2, out var _3);
				_1._0024uyA(item, _2, _3);
				m_owner._0024OBC()._0024qyA(_2);
			}
		}
	}

	public virtual void _0024EpC(BattleActorBase _1, BattleActorBase _1, out DamageInfo _1, out HealInfo _1)
	{
		int num = _0024FpC()?.m_id ?? 0;
		int num2 = 0;
		_0024mPC(_1, 0, 0, out _1, out _1, AttackStage.NormalAttackStage_First, num, num2);
	}

	protected virtual ActionProcessAttackBase _0024xOC()
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024pZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = m_owner;
		m_castProcess = actionProcessCastSkill;
		m_castProcess.m_skillId = _0024AoC();
		m_castProcess.m_changeedSign = m_changeedSkillSign;
		m_castProcess.m_centerGridForSeveralAoeSkill = m_centerGridForSeveralAoeSkill;
		m_castProcess.m_centerEfxGridForSeveralAoeSkill = m_centerEfxGridForSeveralAoeSkill;
		m_castProcess.m_lookAtTargetGrid = m_lookAtTargetGrid;
		m_env._0024FPC(m_castProcess);
		return m_castProcess;
	}

	protected virtual void _0024fpC()
	{
		if (m_skillProxy != null && m_skillProxy._0024iPC())
		{
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = ((m_castProcess != null) ? m_castProcess : _0024xOC());
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024KZA(skillPipeTarget._0024EbC());
		}
	}

	protected virtual ActionProcess _0024FpC()
	{
		return m_castProcess;
	}

	protected void _0024LFA(BattleActorBase _1, SkillFuncType _1, int _1, bool _1, bool _1)
	{
		IBattleActorCompSkillEnv battleActorCompSkillEnv = ((IBattleActorCharCompOwner)_1)._0024xNC();
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_SkillAttack, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0);
		battleActorCompSkillEnv._0024hPC(logicEventDefault);
	}
}
