using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNormalAttackBase : ActorSkillBase
{
	private static readonly List<BufFuncType> _0024sP = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_SkillCanBeATrigerSrcFinalDamageMult,
		BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill
	};

	protected bool m_skillPipeAttackFast;

	protected bool m_skillPipeDoubleHit;

	protected bool m_skillPipeChasingStrikeFast;

	private static List<BufFuncType> _0024SP = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent,
		BufFuncType.BufFuncType_ShieldHeal4SelfOnOverHeal
	};

	public ActorSkillNormalAttackBase(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024kTC()
	{
		return m_charOwner._0024MJC() == this;
	}

	protected override void _0024rTC()
	{
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024hJC())
			{
				_0024hDA(skillPipeTarget);
				break;
			}
		}
		_0024hDA(m_charOwner);
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		_0024MhA(p1, p2, p3);
	}

	protected void _0024MhA(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (m_skillPipeTargetList.Count == 0)
		{
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)_0024QeA();
		if (battleActorChar != null)
		{
			if (battleActorChar._0024iGC())
			{
				return;
			}
			m_skillPipeAttackFast = _0024nhA();
		}
		if (m_skillPipeAttackFast)
		{
			m_processSkillHead.m_isTriggerAttackFast = true;
			_0024PhA(_0024qeA());
			if (!_0024KCA())
			{
				_0024SDA();
				m_processSkillHead.m_isTriggerFightBack = true;
				_0024HvC(_0024qeA(), p2: true);
			}
		}
		else
		{
			_0024RDA();
			_0024sDA(p1: true);
			_0024SDA();
			if (!_0024KCA())
			{
				m_skillPipeChasingStrikeFast = _0024ohA();
				if (m_skillPipeChasingStrikeFast)
				{
					m_skillPipeDoubleHit = false;
					m_processSkillHead.m_isTriggerChasingStrikeFast = true;
				}
				else
				{
					m_skillPipeDoubleHit = _0024NhA();
					if (m_skillPipeDoubleHit)
					{
						m_processSkillHead.m_isTriggerDoubleHit = true;
					}
				}
				_0024jvC(_0024QeA(), AttackStage.NormalAttackStage_First, m_skillPipeDoubleHit);
				if (m_skillPipeDoubleHit)
				{
					_0024jvC(_0024QeA(), AttackStage.NormalAttackStage_Double);
				}
				if (m_skillPipeChasingStrikeFast)
				{
					_0024ivC(_0024QeA());
				}
				if (!_0024KCA() && !_0024qeA()._0024iGC())
				{
					if (!m_skillPipeAttackFast && _0024OhA())
					{
						m_processSkillHead.m_isTriggerFightBack = true;
						_0024qhA(_0024qeA());
						if (_0024KCA() || _0024qeA()._0024iGC())
						{
							goto IL_01a0;
						}
					}
					if (!m_skillPipeChasingStrikeFast && _0024phA())
					{
						m_processSkillHead.m_isTriggerChasingStrike = true;
						_0024IvC(_0024QeA());
					}
				}
			}
		}
		goto IL_01a0;
		IL_01a0:
		if (!_0024KCA() && !_0024qeA()._0024iGC())
		{
			_0024sDA(p1: false);
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_skillPipeAttackFast = false;
		m_skillPipeDoubleHit = false;
		m_skillPipeChasingStrikeFast = false;
	}

	protected bool _0024nhA()
	{
		BattleActorChar battleActorChar = (BattleActorChar)_0024QeA();
		if (battleActorChar == null)
		{
			return false;
		}
		_0024ODA(battleActorChar, m_owner, battleActorChar._0024MJC());
		bool flag = true;
		if (!_0024OhA())
		{
			flag = false;
		}
		else if (m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_FightBackDisableTarget))
		{
			flag = false;
		}
		else
		{
			BattleActorChar battleActorChar2 = _0024qeA();
			if (!m_owner._0024Hi() && !battleActorChar2._0024Hi())
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(m_owner._0024ZgC());
				bool num = careerShowInfo != null && !careerShowInfo.IsMelee;
				bool flag2 = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar2._0024ZgC())?.IsMelee ?? false;
				if ((num & flag2) && Grid2D._0024gFb(p2: (battleActorChar2 != m_cooperateDefender) ? battleActorChar2._0024GGC() : m_cooperateDefenderTarget._0024GGC(), p1: m_owner._0024GGC()) == 1)
				{
					flag = true;
					goto IL_0104;
				}
			}
			flag = (battleActorChar2._0024xhC(FightLogicFlag.FightLogicFlag_FightBackFast) ? true : false);
		}
		goto IL_0104;
		IL_0104:
		_0024pDA(battleActorChar, m_owner);
		return flag;
	}

	protected bool _0024NhA()
	{
		_0024ODA(m_owner, _0024QeA(), this);
		bool result = false;
		if (m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_DoubleHitDisableSelf))
		{
			result = false;
		}
		else
		{
			BattleActorChar battleActorChar = _0024qeA();
			if (battleActorChar != null && battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_DoubleHitDisableTarget))
			{
				result = false;
			}
			else if (_0024kCA(SkillFlag.SkillFlag_DoubleHitInevitable))
			{
				result = true;
			}
			else if (m_charOwner._0024xhC(FightLogicFlag.FightLogicFlag_DoubleHit))
			{
				result = true;
			}
		}
		_0024pDA(m_owner, _0024QeA());
		return result;
	}

	protected bool _0024ohA()
	{
		_0024ODA(m_owner, _0024qeA(), this);
		bool result = false;
		BattleActorChar battleActorChar = _0024qeA();
		if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget))
		{
			result = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			if (charOwner._0024xhC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf))
			{
				result = false;
			}
			else if (charOwner._0024xhC(FightLogicFlag.FightLogicFlag_ChasingStrikeFast))
			{
				result = true;
			}
			else
			{
				Fix64 fix = _0024sdA();
				Fix64 fix2 = battleActorChar._0024ngC();
				if (fix - fix2 > _0024fHA())
				{
					result = true;
				}
			}
		}
		_0024pDA(m_owner, _0024QeA());
		return result;
	}

	protected bool _0024OhA()
	{
		BattleActorChar battleActorChar = _0024qeA();
		ActorSkillBase actorSkillBase = battleActorChar._0024MJC();
		if (actorSkillBase == null)
		{
			return false;
		}
		List<BattleGridInfo4Select> list = null;
		list = ((m_cooperateDefender == null) ? actorSkillBase._0024juC(battleActorChar._0024oGC(), p2: true) : actorSkillBase._0024juC(m_cooperateDefenderTarget._0024oGC(), p2: true));
		bool flag = false;
		_0024ODA(battleActorChar, m_owner, battleActorChar._0024MJC());
		bool flag2 = false;
		foreach (BattleGridInfo4Select item in list)
		{
			if (item.m_selectable && m_owner._0024CI(item.m_battleGrid))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			flag2 = false;
		}
		else if (_0024kCA(SkillFlag.SkillFlag_FightBackDisableTarget))
		{
			flag2 = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			flag2 = !charOwner._0024xhC(FightLogicFlag.FightLogicFlag_FightBackDisableTarget) && !battleActorChar._0024XhC(p1: false) && !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_NearDeath) && !battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_FightBackDisableSelf) && ((charOwner != m_env._0024ERC()._0024Kgd()) ? true : false);
		}
		_0024pDA(battleActorChar, m_owner);
		return flag2;
	}

	protected bool _0024phA()
	{
		_0024ODA(m_owner, _0024QeA(), this);
		bool result = false;
		BattleActorChar battleActorChar = _0024qeA();
		if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget))
		{
			result = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			if (charOwner._0024xhC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf))
			{
				result = false;
			}
			else if (_0024kCA(SkillFlag.SkillFlag_ChasingStrikeInevitable))
			{
				result = true;
			}
			else if (charOwner._0024xhC(FightLogicFlag.FightLogicFlag_ChasingStrikeInevitable))
			{
				result = true;
			}
			else
			{
				Fix64 fix = _0024sdA();
				Fix64 fix2 = battleActorChar._0024ngC();
				if (fix - fix2 > _0024EHA())
				{
					result = true;
				}
			}
		}
		_0024pDA(m_owner, _0024QeA());
		return result;
	}

	protected void _0024PhA(BattleActorChar p1)
	{
		if (_0024ICA())
		{
			m_env._0024ERC()._0024Wed().AttackStage = AttackStage.NormalAttackStage_AttackFast;
		}
		_0024ODA(p1, m_owner, p1._0024MJC());
		p1._0024MJC()._0024hvC(m_charOwner);
		_0024pDA(p1, m_owner);
	}

	protected void _0024qhA(BattleActorChar p1)
	{
		_0024ODA(p1, m_owner, p1._0024MJC());
		p1._0024MJC()._0024HvC(m_charOwner, p2: false);
		_0024pDA(p1, m_owner);
		_0024peA();
	}

	protected virtual void _0024hvC(BattleActorBase p1)
	{
		Dictionary<int, bool> skillAttackCountImmuneResults = m_skillAttackCountImmuneResults;
		m_skillAttackCountImmuneResults = null;
		try
		{
			_0024jvC(p1, AttackStage.NormalAttackStage_AttackFast);
		}
		finally
		{
			m_skillAttackCountImmuneResults = skillAttackCountImmuneResults;
		}
	}

	protected virtual void _0024HvC(BattleActorBase p1, bool p2)
	{
		if (p2)
		{
			_0024OeA(AttackStage.NormalAttackStage_First);
		}
		else
		{
			_0024OeA(AttackStage.NormalAttackStage_AttackFast);
		}
		m_skillPipeTargetList.Clear();
		m_actorIdsDodgeOnActiveSkill.Clear();
		m_skillPipeTargetList.Add(p1);
		_0024jvC(p1, AttackStage.NormalAttackStage_Fightback);
	}

	protected virtual void _0024ivC(BattleActorBase p1)
	{
		_0024jvC(p1, AttackStage.NormalAttackStage_ChasingStrikeFast);
	}

	protected virtual void _0024IvC(BattleActorBase p1)
	{
		_0024jvC(p1, AttackStage.NormalAttackStage_ChasingStrike);
	}

	protected virtual void _0024jvC(BattleActorBase p1, AttackStage p2, bool p3 = false)
	{
		m_owner._0024MAb(m_owner);
		_0024zhA(p2, p1 as BattleActorChar);
		_0024OeA(p2);
		_0024JvC();
		ActionProcessAttackBase actionProcessAttackBase = _0024vhA(p2);
		actionProcessAttackBase.m_owner = m_owner;
		actionProcessAttackBase.m_skillId = _0024wtC();
		actionProcessAttackBase.m_changeedSign = m_changeedSkillSign;
		actionProcessAttackBase._0024Qab(p1._0024wgC());
		m_env._0024CvC(actionProcessAttackBase);
		int id = actionProcessAttackBase.m_id;
		int p4 = 0;
		_0024kvC(p1, 0, 0, out var p5, out var p6, p2, id, p4);
		if (p5 != null && (p5.m_damageFlag & 2) != 0 && _0024ICA() && p2 != AttackStage.NormalAttackStage_AttackFast && p2 != AttackStage.NormalAttackStage_Fightback)
		{
			m_actorIdsDodgeOnActiveSkill.Add(p1._0024wgC());
		}
		AttackInfo attackInfo = new AttackInfo();
		BattleActorBase p7 = (attackInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_owner));
		attackInfo.m_srcSkill = this;
		attackInfo._0024PYA(p1, p5, p6);
		m_owner._0024ghC()._0024LYA(p5);
		if (_0024QhA(p7))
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
		_0024yTC(0, 0);
		_0024wDA();
		_0024peA();
		m_owner._0024nAb(m_owner);
		m_owner._0024hAb();
		_0024jeA();
	}

	protected bool _0024QhA(BattleActorBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		FightCtx fightCtx = m_env._0024ERC()._0024Wed();
		if (fightCtx != null && fightCtx.ActiveSkill != null && fightCtx.ActiveSkill._0024WtC() == p1)
		{
			return true;
		}
		return false;
	}

	protected virtual void _0024JvC()
	{
		if (_0024ICA())
		{
			m_env._0024ERC()._0024Wed().CurStage = BattleActionStage.BeforeAttack;
		}
		m_owner._0024KAb(m_owner);
		m_owner._0024hAb();
		foreach (ActorBufTriggerable item in m_owner._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack))
		{
			item._0024QlC();
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			foreach (ActorBufTriggerable item2 in skillPipeTarget._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack))
			{
				item2._0024QlC();
			}
		}
		m_owner._0024hAb();
		m_owner._0024lAb(m_owner);
		_0024GDA(4);
	}

	protected virtual void _0024kvC(BattleActorBase p1, int p2, int p3, out DamageInfo p4, out HealInfo p5, AttackStage p6, int p7, int p8)
	{
		bool p9 = p6 == AttackStage.NormalAttackStage_Fightback;
		bool p10 = p6 == AttackStage.NormalAttackStage_Double;
		bool p11 = p6 == AttackStage.NormalAttackStage_ChasingStrike || p6 == AttackStage.NormalAttackStage_ChasingStrikeFast;
		bool p12 = p6 == AttackStage.NormalAttackStage_Double;
		_0024lvC(p1, out p4, out p5, p6, p9, p10, p11, p12, p7, p8);
		if (p4 != null && !p4._0024eYA())
		{
			if ((p4.m_damageFlag & 0x10) != 0)
			{
				_0024YhA();
			}
			if ((p4.m_damageFlag & 2) == 0)
			{
				_0024ZhA(p4);
			}
		}
	}

	protected virtual void _0024KvC()
	{
		if (_0024ICA())
		{
			m_env._0024ERC()._0024Wed().CurStage = BattleActionStage.AfterAttack;
		}
		m_owner._0024KAb(m_owner);
		m_owner._0024hAb();
		foreach (ActorBufTriggerable item in m_owner._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack))
		{
			item._0024QlC();
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			foreach (ActorBufTriggerable item2 in skillPipeTarget._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack))
			{
				item2._0024QlC();
			}
		}
		m_owner._0024hAb();
		m_owner._0024lAb(m_owner);
	}

	protected virtual void _0024lvC(BattleActorBase p1, out DamageInfo p2, out HealInfo p3, AttackStage p4, bool p5, bool p6, bool p7, bool p8, int p9, int p10)
	{
		m_owner._0024ehC(this, p1);
		p1._0024EhC(this, m_owner);
		p2 = null;
		p3 = null;
		_0024CUC(p1, p5, p6, p7, p5: false, out p2, out p3);
		bool flag = (!p5 || _0024QhA(m_charOwner)) && _0024dqA(p2);
		_0024dHA(p1, p3);
		_0024CHA(p1, p2);
		_0024BHA(p1, p2);
		m_owner._0024fhC();
		p1._0024FhC();
		if (p3 != null)
		{
			if (p3.m_shieldHeal == 0)
			{
				_0024rhA(p3, _0024NCA(), p8, p9, p10);
			}
			else
			{
				_0024ShA(p3, p9, p10);
			}
			_0024DHA(p1, p3);
		}
		else
		{
			if (p2 == null)
			{
				return;
			}
			switch (p4)
			{
			case AttackStage.NormalAttackStage_AttackFast:
				p2.m_damageFlag |= 64;
				break;
			case AttackStage.NormalAttackStage_ChasingStrike:
			case AttackStage.NormalAttackStage_ChasingStrikeFast:
				p2.m_damageFlag |= 256;
				break;
			case AttackStage.NormalAttackStage_Double:
				p2.m_damageFlag |= 128;
				break;
			case AttackStage.NormalAttackStage_Fightback:
				p2.m_damageFlag |= 512;
				break;
			}
			_0024cHA(p2, _0024QhA(m_charOwner), p3: false);
			if (flag)
			{
				p2.m_damage = 0;
				p2.m_damageFlag |= 4;
			}
			p1._0024zGC(p2);
			if (p2._0024eYA())
			{
				return;
			}
			ActionProcess actionProcess = p1._0024yab(p1, p2, p9, p10);
			if (p1._0024iGC() && actionProcess != null)
			{
				BattleActorChar battleActorChar = ((IBattleActorCharCompOwner)p1)._0024PtC()._0024qPC() as BattleActorChar;
				int p11 = 0;
				int p12 = 0;
				if (battleActorChar != null)
				{
					p11 = battleActorChar._0024wgC();
					p12 = battleActorChar._0024kJC();
				}
				m_owner._0024xab(p1, _0024NCA(), p4: false, actionProcess.m_id, 0, p11, p12);
				p1._0024qi(battleActorChar, p2.m_sourceInfo);
			}
		}
	}

	public static void _0024rhA(HealInfo p1, DeadType p2, bool p3 = false, int p4 = 0, int p5 = 0, bool p6 = true)
	{
		if (p1.m_destActor == null || p1.m_srcActor == null || p1.m_destActor._0024di())
		{
			return;
		}
		bool flag = false;
		p1.m_reverseHealInfo.Clear();
		List<UTuple<Fix64, BattleActorBase, int>> list = new List<UTuple<Fix64, BattleActorBase, int>>();
		foreach (ActorBufHeal2Damage item in p1.m_destActor._0024ohC<ActorBufHeal2Damage>(BufFuncType.BufFuncType_Heal2Damage))
		{
			if (item._0024WlC())
			{
				flag = true;
				Fix64 p7 = (Fix64)p1.m_heal * ((Fix64)item._0024gp() / Formula.Fix64_10000);
				BattleActorBase p8 = item._0024bl();
				list.Add(new UTuple<Fix64, BattleActorBase, int>(p7, p8, item._0024wK()));
			}
		}
		foreach (ActorBufHealSource2Damage item2 in p1.m_srcActor._0024ohC<ActorBufHealSource2Damage>(BufFuncType.BufFuncType_HealSource2Damage))
		{
			if (item2._0024WlC())
			{
				flag = true;
				Fix64 p9 = (Fix64)p1.m_heal * ((Fix64)item2._0024op() / Formula.Fix64_10000);
				BattleActorBase p10 = item2._0024bl();
				list.Add(new UTuple<Fix64, BattleActorBase, int>(p9, p10, item2._0024wK()));
			}
		}
		IEnumerable<ActorBufDamage2Heal> enumerable = (p6 ? p1.m_destActor._0024ohC<ActorBufDamage2Heal>(BufFuncType.BufFuncType_Damage2Heal) : null);
		foreach (UTuple<Fix64, BattleActorBase, int> item3 in list)
		{
			DamageInfo damageInfo = new DamageInfo();
			damageInfo.m_damage = (int)(long)item3.Item1;
			damageInfo.m_srcActor = item3.Item2;
			damageInfo.m_damageSign = ActorSign.ActorSign_None;
			damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
			damageInfo.m_destActor = p1.m_destActor;
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, item3.Item3);
			if (p6)
			{
				List<ActorBufDamage2Heal> list2 = new List<ActorBufDamage2Heal>();
				foreach (ActorBufDamage2Heal item4 in enumerable)
				{
					if (item4._0024nM(damageInfo))
					{
						list2.Add(item4);
					}
				}
				if (list2.Count > 0)
				{
					p1.m_destActor._0024eI(damageInfo, list2, p3: true);
					continue;
				}
			}
			p1.m_destActor._0024ni(damageInfo);
			ActionProcess actionProcess = p1.m_destActor._0024yab(p1.m_destActor, damageInfo, p4, p5);
			if (p1.m_destActor._0024iGC() && actionProcess != null)
			{
				BattleActorChar battleActorChar = item3.Item2 as BattleActorChar;
				int p11 = 0;
				int p12 = 0;
				if (battleActorChar != null)
				{
					p11 = battleActorChar._0024wgC();
					p12 = battleActorChar._0024kJC();
				}
				p1.m_srcActor._0024xab(p1.m_destActor, p2, p4: false, actionProcess.m_id, 0, p11, p12);
				BattleActorBase srcActor = damageInfo.m_srcActor;
				p1.m_destActor._0024qi(srcActor, damageInfo.m_sourceInfo);
			}
			p1.m_reverseHealInfo.Add(damageInfo);
			if (p1.m_destActor._0024iGC())
			{
				return;
			}
		}
		if (!flag)
		{
			_0024RhA(p1, p4, p5);
		}
	}

	public static void _0024RhA(HealInfo p1, int p2 = 0, int p3 = 0)
	{
		_0024shA(p1, p1.m_destActor.GetCurrHp(), p1.m_destActor._0024UGC());
		p1.m_destActor._0024ahC(p1);
		p1.m_destActor._0024BAb(p1.m_destActor, p1, p2, p3);
	}

	protected static void _0024shA(HealInfo p1, int p2, int p3)
	{
		int num = (p1.m_showHeal = p1.m_heal);
		if (num + p2 > p3)
		{
			if (p1.m_overHeal == 0)
			{
				p1.m_overHeal = num - (p3 - p2);
			}
			p1.m_heal = p3 - p2;
		}
	}

	public static void _0024ShA(HealInfo p1, int p2 = 0, int p3 = 0)
	{
		if (p1.m_destActor != null && p1.m_srcActor != null)
		{
			_0024thA(p1, p1.m_destActor._0024VkC(), p1.m_destActor._0024xkC());
			p1.m_destActor._0024AhC(p1);
			p1.m_destActor._0024BAb(p1.m_destActor, p1, p2, p3);
		}
	}

	protected static void _0024thA(HealInfo p1, int p2, int p3)
	{
		if ((p1.m_showShieldHeal = p1.m_shieldHeal) + p2 > p3)
		{
			p1.m_shieldHeal = p3 - p2;
		}
	}

	protected ActionProcessNormalAttack _0024ThA()
	{
		return ProcessFactory._0024vab<ActionProcessNormalAttack>(ProcessType.ProcessType_NormalAttack);
	}

	protected ActionProcessNormalAttackFast _0024uhA()
	{
		return ProcessFactory._0024vab<ActionProcessNormalAttackFast>(ProcessType.ProcessType_NormalAttackFast);
	}

	protected ActionProcessNormalDoubleHit _0024UhA()
	{
		return ProcessFactory._0024vab<ActionProcessNormalDoubleHit>(ProcessType.ProcessType_NormalDoubleHit);
	}

	protected virtual void _0024LvC(int p1, int p2, BattleActorBase p3, DamageInfo p4, HealInfo p5, bool p6 = false)
	{
	}

	protected ActionProcessAttackBase _0024vhA(AttackStage p1)
	{
		return p1 switch
		{
			AttackStage.NormalAttackStage_First => (ActionProcessAttackBase)_0024ThA(), 
			AttackStage.NormalAttackStage_Double => _0024UhA(), 
			AttackStage.NormalAttackStage_Fightback => _0024WhA(), 
			AttackStage.NormalAttackStage_ChasingStrike => _0024VhA(), 
			AttackStage.NormalAttackStage_ChasingStrikeFast => _0024whA(), 
			AttackStage.NormalAttackStage_AttackFast => _0024uhA(), 
			_ => throw new ArgumentOutOfRangeException("attackStage", p1, null), 
		};
	}

	protected ActionProcessNormalChasingStrike _0024VhA()
	{
		return ProcessFactory._0024vab<ActionProcessNormalChasingStrike>(ProcessType.ProcessType_NormalChasingStrike);
	}

	protected ActionProcessNormalChasingStrikeFast _0024whA()
	{
		return ProcessFactory._0024vab<ActionProcessNormalChasingStrikeFast>(ProcessType.ProcessType_NormalChasingStrikeFast);
	}

	protected ActionProcessNormalFightBack _0024WhA()
	{
		return ProcessFactory._0024vab<ActionProcessNormalFightBack>(ProcessType.ProcessType_NormalFightBack);
	}

	protected ActionProcessCooperateProcess _0024xhA()
	{
		return ProcessFactory._0024vab<ActionProcessCooperateProcess>(ProcessType.ProcessType_CooperateAttack);
	}

	protected void _0024XhA(BattleActorBase p1, SkillFuncType p2, AttackStage p3, int p4, bool p5, bool p6)
	{
		LogicEventDefault p7 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_NoramalAttack, (int)p2, (int)p3, p4, p5 ? 1 : 0, p6 ? 1 : 0);
		p1._0024NGC(p7);
	}

	protected void _0024yhA(SkillFuncType p1, AttackStage p2, int p3, bool p4, bool p5)
	{
		LogicEventDefault p6 = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_NoramalAttack, (int)p1, (int)p2, p3, p4 ? 1 : 0, p5 ? 1 : 0);
		m_env._0024evC(p6);
	}

	protected void _0024YhA()
	{
		LogicEventDefault p = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_KillTarget);
		m_env._0024evC(p);
	}

	protected void _0024zhA(AttackStage p1, BattleActorChar p2)
	{
		LogicEventAttack p3 = new LogicEventAttack(p1, p2);
		m_env._0024evC(p3);
	}

	protected void _0024ZhA(DamageInfo p1)
	{
		LogicEventDamage p2 = new LogicEventDamage(p1);
		m_env._0024evC(p2);
	}

	protected void _0024aHA(HealInfo p1)
	{
		LogicEventHeal p2 = new LogicEventHeal(p1);
		m_env._0024evC(p2);
	}

	public void _0024AHA(BattleActorBase p1, out int p2, out int p3, out int p4, out int p5, out bool p6, out bool p7, out bool p8, out bool p9, out bool p10, out bool p11, out bool p12)
	{
		m_env._0024ERC()._0024sgd(p1: true);
		try
		{
			p2 = 0;
			p3 = 0;
			p4 = 0;
			p5 = 0;
			p6 = false;
			p7 = false;
			p8 = false;
			p9 = false;
			p11 = false;
			p12 = false;
			m_skillPipeTargetList.Clear();
			m_skillPipeTargetList.Add(p1);
			p10 = p1._0024NgC() >= Formula.Fix64_10000;
			int num = m_owner.GetCurrHp();
			int num2 = p1.GetCurrHp();
			p6 = _0024nhA();
			DamageInfo p13;
			HealInfo p14;
			DamageInfo p15;
			HealInfo p16;
			if (p6)
			{
				if (p1._0024piC(p1._0024fiC()) is ActorSkillNormalAttackBase actorSkillNormalAttackBase)
				{
					actorSkillNormalAttackBase._0024bHA(m_owner, p2: false, p3: false, p4: false, p5: false, p6: true, out p13, out p14);
					if (p13 != null)
					{
						p4 += p13.m_damage;
						num -= p13.m_damage;
						p12 = p13.m_signRestraint > 0;
					}
					if (p14 != null)
					{
						p5 += p14.m_heal;
						num += p14.m_heal;
					}
					if (num > 0)
					{
						_0024bHA(p1, p2: true, p3: true, p4: false, p5: false, p6: true, out p15, out p16);
						if (p15 != null)
						{
							p2 += p15.m_damage;
							num2 -= p15.m_damage;
							p11 = p15.m_signRestraint > 0;
						}
						if (p16 != null)
						{
							p3 += p16.m_heal;
							num2 += p16.m_heal;
						}
					}
				}
			}
			else
			{
				_0024bHA(p1, p2: false, p3: true, p4: false, p5: false, p6: true, out p15, out p16);
				if (p15 != null)
				{
					p2 += p15.m_damage;
					num2 -= p15.m_damage;
					p11 = p15.m_signRestraint > 0;
				}
				if (p16 != null)
				{
					p3 += p16.m_heal;
					num2 += p16.m_heal;
				}
				p7 = _0024NhA();
				if (p7)
				{
					_0024bHA(p1, p2: false, p3: true, p4: true, p5: false, p6: true, out p15, out p16);
					if (p15 != null)
					{
						p2 += p15.m_damage;
						num2 -= p15.m_damage;
						p11 = p15.m_signRestraint > 0;
					}
					if (p16 != null)
					{
						p3 += p16.m_heal;
						num2 += p16.m_heal;
					}
				}
				if (num2 > 0)
				{
					bool flag = _0024ohA();
					if (flag)
					{
						p9 = true;
						_0024bHA(p1, p2: false, p3: true, p4: false, p5: true, p6: true, out p15, out p16);
						if (p15 != null)
						{
							p2 += p15.m_damage;
							num2 -= p15.m_damage;
							p11 = p15.m_signRestraint > 0;
						}
						if (p16 != null)
						{
							p3 += p16.m_heal;
							num2 += p16.m_heal;
						}
					}
					if (num2 > 0)
					{
						p8 = _0024OhA();
						if (p8 && p1._0024piC(p1._0024fiC()) is ActorSkillNormalAttackBase actorSkillNormalAttackBase2)
						{
							actorSkillNormalAttackBase2._0024bHA(m_owner, p2: true, p3: false, p4: false, p5: false, p6: true, out p13, out p14);
							if (p13 != null)
							{
								p4 += p13.m_damage;
								num -= p13.m_damage;
								p12 = p13.m_signRestraint > 0;
							}
							if (p14 != null)
							{
								p5 += p14.m_heal;
								num += p14.m_heal;
							}
						}
						if (!((num <= 0) | flag))
						{
							p9 = _0024phA() || _0024ohA();
							if (p9)
							{
								_0024bHA(p1, p2: false, p3: true, p4: false, p5: true, p6: true, out p15, out p16);
								if (p15 != null)
								{
									p2 += p15.m_damage;
									p11 = p15.m_signRestraint > 0;
								}
								if (p16 != null)
								{
									p3 += p16.m_heal;
								}
							}
						}
					}
				}
			}
			m_skillPipeTargetList.Clear();
		}
		finally
		{
			m_env._0024ERC()._0024sgd(p1: false);
		}
	}

	public virtual void _0024CUC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, out DamageInfo p6, out HealInfo p7)
	{
		p6 = null;
		p7 = null;
		BattleActorBase currentCalcAttackTarget = m_currentCalcAttackTarget;
		m_currentCalcAttackTarget = p1;
		try
		{
			switch (_0024mvC())
			{
			case SkillDamageType.SkillDamageType_None:
			case SkillDamageType.SkillDamageType_Physic:
				p6 = _0024bdA(p1, p2, p3, p4, p5);
				break;
			case SkillDamageType.SkillDamageType_Magic:
				p6 = _0024BdA(p1, p2, p3, p4, p5);
				break;
			case SkillDamageType.SkillDamageType_Absolute:
				p6 = _0024cdA(p1, p2, p3, p4, p5);
				break;
			case SkillDamageType.SkillDamageType_Heal:
				p7 = _0024EdA(p1);
				break;
			case SkillDamageType.SkillDamageType_ShieldHeal:
				p7 = _0024fdA(p1);
				break;
			case SkillDamageType.SkillDamageType_KillMe:
				p6 = _0024ddA(p1);
				break;
			case SkillDamageType.SkillDamageType_SpecialAbsolute:
				p6 = _0024CdA(p1);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (p6 != null && DirectSrcBuf != null && DirectSrcBuf._0024Ul(FightLogicFlag.FightLogicFlag_DamageIgnoreShield))
			{
				p6.m_isIgnoreShield = true;
			}
			_0024eHA(p6);
			m_changeedDamageType = null;
			if (m_skillProxy != null)
			{
				m_skillProxy._0024FvC(p1, p2, p3, p4, p5, p6, p7);
			}
		}
		finally
		{
			m_currentCalcAttackTarget = currentCalcAttackTarget;
		}
	}

	public void _0024bHA(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, bool p6, out DamageInfo p7, out HealInfo p8)
	{
		_0024CUC(p1, p2, p4, p5, p6, out p7, out p8);
		_0024cHA(p7, p3, p3: true);
		if (!p2 | p3)
		{
			_0024dqA(p7, p2: true);
		}
		if (p7 != null && p7.m_damage > 0 && p1 is BattleActorChar battleActorChar && battleActorChar._0024TkC() && !battleActorChar._0024ukC())
		{
			battleActorChar._0024hKC()._0024qsC(p7);
		}
	}

	public void _0024BHA(BattleActorBase p1, DamageInfo p2)
	{
		if (p2 == null || !_0024ICA())
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024qhC(_0024sP))
		{
			if (item._0024WlC() && item is IActorBufModifyDamageValueBySkillCanBeATriggerSrc actorBufModifyDamageValueBySkillCanBeATriggerSrc)
			{
				p2.m_damage = actorBufModifyDamageValueBySkillCanBeATriggerSrc._0024hmC(p2.m_damage);
			}
		}
	}

	protected void _0024cHA(DamageInfo p1, bool p2, bool p3)
	{
		if (p1 != null && m_env != null)
		{
			m_env._0024ERC()._0024Ied(m_charOwner, this, p1, p2, p3);
		}
	}

	public void _0024CHA(BattleActorBase p1, DamageInfo p2)
	{
		if (p2 == null || !_0024ICA())
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024ohC<ActorBufBase>(BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent))
		{
			if (item._0024WlC())
			{
				((ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)item)._0024hS(p2.m_damage);
			}
		}
	}

	protected void _0024dHA(BattleActorBase p1, HealInfo p2)
	{
		if (p2 != null && _0024ICA())
		{
			p2.m_overHeal = 0;
			if (p2.m_heal + p1.GetCurrHp() > p1._0024UGC())
			{
				p2.m_overHeal = p2.m_heal - (p1._0024UGC() - p1.GetCurrHp());
			}
		}
	}

	protected void _0024DHA(BattleActorBase p1, HealInfo p2)
	{
		if (p2 == null || !p2._0024fYA() || !_0024ICA())
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024PhC(_0024SP))
		{
			if (item._0024WlC() && item is IActorBufTriggerOnOverHeal actorBufTriggerOnOverHeal)
			{
				actorBufTriggerOnOverHeal._0024PnC(p2.m_overHeal);
			}
		}
	}

	private void _0024eHA(DamageInfo p1)
	{
		if (p1 != null && DirectSrcBuf != null && DirectSrcBuf._0024Ul(FightLogicFlag.FightLogicFlag_IsGuardAttack))
		{
			p1.m_isFromGuardAttack = true;
		}
	}

	protected bool _0024dqA(DamageInfo p1, bool p2 = false)
	{
		if (p1 == null || m_isCooperateSkillAttack || p1.m_isFromCooperate || m_srcBufId.HasValue || p1.m_sourceInfo == null || p1.m_sourceInfo.m_srcType != DamageSourceType.Skill)
		{
			return false;
		}
		int key = p1.m_destActor._0024wgC();
		if (p2 || m_skillAttackCountImmuneResults == null || !m_skillAttackCountImmuneResults.TryGetValue(key, out var value))
		{
			BattleActorBase currentCalcAttackTarget = m_currentCalcAttackTarget;
			m_currentCalcAttackTarget = p1.m_destActor;
			bool p3;
			try
			{
				value = p1.m_destActor._0024gj(m_charOwner._0024wgC(), !p2, out p3);
			}
			finally
			{
				m_currentCalcAttackTarget = currentCalcAttackTarget;
			}
			if (!p2 & p3)
			{
				if (m_skillAttackCountImmuneResults == null)
				{
					m_skillAttackCountImmuneResults = new Dictionary<int, bool>();
				}
				m_skillAttackCountImmuneResults.set_Item(key, value);
			}
		}
		if (value)
		{
			p1.m_damage = 0;
			p1.m_damageFlag |= 4;
		}
		return value;
	}

	public virtual SkillDamageType _0024mvC()
	{
		if (m_damageType.HasValue)
		{
			return m_damageType.Value;
		}
		using (IEnumerator<ActorBufAttackTypeExchange> enumerator = m_owner._0024ohC<ActorBufAttackTypeExchange>(BufFuncType.BufFuncType_AttackTypeExchange).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ActorBufAttackTypeExchange current = enumerator.Current;
				m_changeedDamageType = current._0024HK(m_conf.SkillDamageType);
			}
		}
		SkillDamageType result = m_conf.SkillDamageType;
		if (m_changeedDamageType.HasValue)
		{
			result = m_changeedDamageType.Value;
		}
		return result;
	}

	protected Fix64 _0024EHA()
	{
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataConfigableConst(1).Value);
	}

	protected Fix64 _0024fHA()
	{
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataConfigableConst(2).Value);
	}

	public bool _0024FHA()
	{
		return m_skillPipeAttackFast;
	}
}
