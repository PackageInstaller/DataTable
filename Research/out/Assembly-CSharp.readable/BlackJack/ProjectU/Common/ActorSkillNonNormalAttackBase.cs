using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttackBase : ActorSkillNormalAttackBase
{
	public sealed class ActorSkillCooperateAttack
	{
		private readonly ActorSkillNonNormalAttackBase _0024zO;

		public ActorSkillCooperateAttack(ActorSkillNonNormalAttackBase p1)
		{
			_0024zO = p1;
		}

		public ActionProcessAttackBase _0024SFA(BattleActorChar p1, List<int> p2)
		{
			bool isCooperateSkillAttack = _0024zO.m_isCooperateSkillAttack;
			_0024zO.m_isCooperateSkillAttack = true;
			try
			{
				_0024zO._0024ITC(p1: true);
				_0024zO.m_skillPipeTargetList.Clear();
				_0024zO.m_skillPipeTargetList.Add(p1);
				_0024zO._0024eTC(p1._0024oGC(), p2: false, p2);
				return (ActionProcessAttackBase)_0024zO._0024cUC();
			}
			finally
			{
				_0024zO.m_isCooperateSkillAttack = isCooperateSkillAttack;
			}
		}

		public AttackInfo _0024tFA()
		{
			return _0024zO._0024VDA();
		}
	}

	protected ActionProcessAttackBase m_castProcess;

	public ActorSkillNonNormalAttackBase(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024kTC()
	{
		return false;
	}

	public override int _0024PTC()
	{
		if (m_castProcess != null)
		{
			return m_castProcess.m_id;
		}
		return base._0024PTC();
	}

	protected override void _0024rTC()
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		_0024OeA(AttackStage.NormalAttackStage_First);
		m_owner._0024MAb(m_owner, p2);
		_0024JvC();
		if (!p2)
		{
			_0024BUC();
		}
		_0024pFA();
		AttackInfo attackInfo = new AttackInfo();
		BattleActorBase p4 = (attackInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_owner));
		attackInfo.m_srcSkill = this;
		_0024aUC(attackInfo);
		if (_0024QhA(p4))
		{
			_0024WDA(attackInfo);
			m_owner._0024ghC()._0024mYA(attackInfo);
		}
		else
		{
			m_owner._0024ghC()._0024IYA(attackInfo);
			m_owner._0024ghC()._0024MYA(attackInfo);
		}
		_0024KvC();
		_0024PFA();
		_0024yTC(0, 0);
		_0024peA();
		m_owner._0024nAb(m_owner);
		_0024jeA();
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_castProcess = null;
	}

	public void _0024oFA(BattleActorBase p1, out int p2, out int p3)
	{
		m_env._0024ERC()._0024sgd(p1: true);
		try
		{
			p2 = 0;
			p3 = 0;
			_0024bHA(p1, p2: false, p3: true, p4: false, p5: false, p6: true, out var p4, out var p5);
			if (p4 != null)
			{
				p2 += p4.AllDamage;
			}
			if (p5 != null)
			{
				p3 += p5.m_heal;
			}
		}
		finally
		{
			m_env._0024ERC()._0024sgd(p1: false);
		}
	}

	private bool _0024OFA()
	{
		if (m_conf.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithTridentDamageShare || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalAttachBuf2TargetWithLinerChangeLevel || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithDistanceDampedDamage || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterInEffectTargets || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalAttackAndBounceFlyingObjectHit || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterV2 || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_AttachBufOnTwoPos || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter || m_conf.SkillFuncType == SkillFuncType.SkillFuncType_CoverGroundBuffNonNormal)
		{
			return true;
		}
		return false;
	}

	protected void _0024pFA()
	{
		if (!_0024OFA() && m_conf.FuncParams.Count >= 3 && m_conf.FuncParams.get_Item(1) == 0)
		{
			_0024qFA();
		}
	}

	protected void _0024PFA()
	{
		if (!_0024OFA() && m_conf.FuncParams.Count >= 3 && m_conf.FuncParams.get_Item(1) != 0)
		{
			_0024qFA();
		}
	}

	private void _0024qFA()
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
			if (m_charOwner != null && !m_charOwner._0024iGC())
			{
				m_charOwner._0024AHC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
			return;
		}
		foreach (BattleActorChar item in _0024AUC())
		{
			if (item != null && !item._0024iGC())
			{
				item._0024AHC(num, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}

	protected virtual IEnumerable<BattleActorBase> _0024AUC()
	{
		return m_skillPipeTargetList;
	}

	protected virtual void _0024aUC(AttackInfo p1)
	{
		if (m_skillProxy != null)
		{
			m_skillProxy._0024EvC(p1);
		}
		else
		{
			_0024zuC(p1);
		}
	}

	public virtual void _0024zuC(AttackInfo p1)
	{
		_0024QFA(p1, m_skillPipeTargetList);
	}

	protected void _0024QFA(AttackInfo p1, List<BattleActorBase> p2)
	{
		_0024rFA(p1, p2);
		_0024RFA(p1, p2);
	}

	protected void _0024rFA(AttackInfo p1, List<BattleActorBase> p2)
	{
		foreach (BattleActorBase item in p2)
		{
			if (!item._0024iGC() && item.MasterID > 0)
			{
				_0024bUC(m_owner, item, out var p3, out var p4);
				p1._0024PYA(item, p3, p4);
				m_owner._0024ghC()._0024LYA(p3);
			}
		}
	}

	protected void _0024RFA(AttackInfo p1, List<BattleActorBase> p2)
	{
		foreach (BattleActorBase item in p2)
		{
			if (!item._0024iGC() && item.MasterID <= 0)
			{
				_0024bUC(m_owner, item, out var p3, out var p4);
				p1._0024PYA(item, p3, p4);
				m_owner._0024ghC()._0024LYA(p3);
			}
		}
	}

	public virtual void _0024bUC(BattleActorBase p1, BattleActorBase p2, out DamageInfo p3, out HealInfo p4)
	{
		int p5 = _0024cUC()?.m_id ?? 0;
		int p6 = 0;
		_0024kvC(p2, 0, 0, out p3, out p4, AttackStage.NormalAttackStage_First, p5, p6);
	}

	protected virtual ActionProcessAttackBase _0024TuC()
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024vab<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = m_owner;
		m_castProcess = actionProcessCastSkill;
		m_castProcess.m_skillId = _0024wtC();
		m_castProcess.m_changeedSign = m_changeedSkillSign;
		m_castProcess.m_centerGridForSeveralAoeSkill = m_centerGridForSeveralAoeSkill;
		m_castProcess.m_centerEfxGridForSeveralAoeSkill = m_centerEfxGridForSeveralAoeSkill;
		m_castProcess.m_lookAtTargetGrid = m_lookAtTargetGrid;
		m_env._0024CvC(m_castProcess);
		return m_castProcess;
	}

	protected virtual void _0024BUC()
	{
		if (m_skillProxy != null && m_skillProxy._0024fvC())
		{
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = ((m_castProcess != null) ? m_castProcess : _0024TuC());
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
		}
	}

	protected virtual ActionProcess _0024cUC()
	{
		return m_castProcess;
	}

	protected void _0024sFA(BattleActorBase p1, SkillFuncType p2, int p3, bool p4, bool p5)
	{
		IBattleActorCompSkillEnv battleActorCompSkillEnv = ((IBattleActorCharCompOwner)p1)._0024StC();
		LogicEventDefault p6 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_SkillAttack, (int)p2, p3, p4 ? 1 : 0, p5 ? 1 : 0);
		battleActorCompSkillEnv._0024evC(p6);
	}
}
