using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNormalAttackBase : ActorSkillBase
{
	private static readonly List<BufFuncType> _0024iP = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_SkillCanBeATrigerSrcFinalDamageMult,
		BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill
	};

	protected bool m_skillPipeAttackFast;

	protected bool m_skillPipeDoubleHit;

	protected bool m_skillPipeChasingStrikeFast;

	private static List<BufFuncType> _0024IP = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent,
		BufFuncType.BufFuncType_ShieldHeal4SelfOnOverHeal
	};

	public ActorSkillNormalAttackBase(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024LSC()
	{
		return m_charOwner._0024QIC() == this;
	}

	protected override void _0024RSC()
	{
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024lIC())
			{
				_0024cDA(skillPipeTarget);
				break;
			}
		}
		_0024cDA(m_charOwner);
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024yGA(_1, _1, _1);
	}

	protected void _0024yGA(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_skillPipeTargetList.Count == 0)
		{
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)_0024meA();
		if (battleActorChar != null)
		{
			if (battleActorChar._0024MFC())
			{
				return;
			}
			m_skillPipeAttackFast = _0024YGA();
		}
		if (m_skillPipeAttackFast)
		{
			m_processSkillHead.m_isTriggerAttackFast = true;
			_0024bhA(_0024LeA());
			if (!_0024FCA())
			{
				_0024oDA();
				m_processSkillHead.m_isTriggerFightBack = true;
				_0024huC(_0024LeA(), _1: true);
			}
		}
		else
		{
			_0024nDA();
			_0024NDA(_1: true);
			_0024oDA();
			if (!_0024FCA())
			{
				m_skillPipeChasingStrikeFast = _0024ZGA();
				if (m_skillPipeChasingStrikeFast)
				{
					m_skillPipeDoubleHit = false;
					m_processSkillHead.m_isTriggerChasingStrikeFast = true;
				}
				else
				{
					m_skillPipeDoubleHit = _0024zGA();
					if (m_skillPipeDoubleHit)
					{
						m_processSkillHead.m_isTriggerDoubleHit = true;
					}
				}
				_0024IuC(_0024meA(), AttackStage.NormalAttackStage_First, m_skillPipeDoubleHit);
				if (m_skillPipeDoubleHit)
				{
					_0024IuC(_0024meA(), AttackStage.NormalAttackStage_Double);
				}
				if (m_skillPipeChasingStrikeFast)
				{
					_0024HuC(_0024meA());
				}
				if (!_0024FCA() && !_0024LeA()._0024MFC())
				{
					if (!m_skillPipeAttackFast && _0024ahA())
					{
						m_processSkillHead.m_isTriggerFightBack = true;
						_0024BhA(_0024LeA());
						if (_0024FCA() || _0024LeA()._0024MFC())
						{
							goto IL_01a0;
						}
					}
					if (!m_skillPipeChasingStrikeFast && _0024AhA())
					{
						m_processSkillHead.m_isTriggerChasingStrike = true;
						_0024iuC(_0024meA());
					}
				}
			}
		}
		goto IL_01a0;
		IL_01a0:
		if (!_0024FCA() && !_0024LeA()._0024MFC())
		{
			_0024NDA(_1: false);
		}
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_skillPipeAttackFast = false;
		m_skillPipeDoubleHit = false;
		m_skillPipeChasingStrikeFast = false;
	}

	protected bool _0024YGA()
	{
		BattleActorChar battleActorChar = (BattleActorChar)_0024meA();
		if (battleActorChar == null)
		{
			return false;
		}
		_0024kDA(battleActorChar, m_owner, battleActorChar._0024QIC());
		bool flag = true;
		if (!_0024ahA())
		{
			flag = false;
		}
		else if (m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_FightBackDisableTarget))
		{
			flag = false;
		}
		else
		{
			BattleActorChar battleActorChar2 = _0024LeA();
			if (!m_owner._0024Hi() && !battleActorChar2._0024Hi())
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(m_owner._0024eFC());
				bool num = careerShowInfo != null && !careerShowInfo.IsMelee;
				bool flag2 = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar2._0024eFC())?.IsMelee ?? false;
				if (num & flag2)
				{
					Grid2D grid2D = ((battleActorChar2 != m_cooperateDefender) ? battleActorChar2._0024lFC() : m_cooperateDefenderTarget._0024lFC());
					if (Grid2D._0024afb(m_owner._0024lFC(), grid2D) == 1)
					{
						flag = true;
						goto IL_0104;
					}
				}
			}
			flag = (battleActorChar2._0024bGC(FightLogicFlag.FightLogicFlag_FightBackFast) ? true : false);
		}
		goto IL_0104;
		IL_0104:
		_0024KDA(battleActorChar, m_owner);
		return flag;
	}

	protected bool _0024zGA()
	{
		_0024kDA(m_owner, _0024meA(), this);
		bool result = false;
		if (m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_DoubleHitDisableSelf))
		{
			result = false;
		}
		else
		{
			BattleActorChar battleActorChar = _0024LeA();
			if (battleActorChar != null && battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_DoubleHitDisableTarget))
			{
				result = false;
			}
			else if (_0024fCA(SkillFlag.SkillFlag_DoubleHitInevitable))
			{
				result = true;
			}
			else if (m_charOwner._0024bGC(FightLogicFlag.FightLogicFlag_DoubleHit))
			{
				result = true;
			}
		}
		_0024KDA(m_owner, _0024meA());
		return result;
	}

	protected bool _0024ZGA()
	{
		_0024kDA(m_owner, _0024LeA(), this);
		bool result = false;
		BattleActorChar battleActorChar = _0024LeA();
		if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget))
		{
			result = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			if (charOwner._0024bGC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf))
			{
				result = false;
			}
			else if (charOwner._0024bGC(FightLogicFlag.FightLogicFlag_ChasingStrikeFast))
			{
				result = true;
			}
			else
			{
				Fix64 fix = _0024ndA();
				Fix64 fix2 = battleActorChar._0024RfC();
				if (fix - fix2 > _0024QhA())
				{
					result = true;
				}
			}
		}
		_0024KDA(m_owner, _0024meA());
		return result;
	}

	protected bool _0024ahA()
	{
		BattleActorChar battleActorChar = _0024LeA();
		ActorSkillBase actorSkillBase = battleActorChar._0024QIC();
		if (actorSkillBase == null)
		{
			return false;
		}
		List<BattleGridInfo4Select> list = null;
		list = ((m_cooperateDefender == null) ? actorSkillBase._0024jtC(battleActorChar._0024SFC(), _1: true) : actorSkillBase._0024jtC(m_cooperateDefenderTarget._0024SFC(), _1: true));
		bool flag = false;
		_0024kDA(battleActorChar, m_owner, battleActorChar._0024QIC());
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
		else if (_0024fCA(SkillFlag.SkillFlag_FightBackDisableTarget))
		{
			flag2 = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			flag2 = !charOwner._0024bGC(FightLogicFlag.FightLogicFlag_FightBackDisableTarget) && !battleActorChar._0024BGC(false, true) && !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_NearDeath) && !battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_FightBackDisableSelf) && ((charOwner != m_env._0024gQC()._0024Ifd()) ? true : false);
		}
		_0024KDA(battleActorChar, m_owner);
		return flag2;
	}

	protected bool _0024AhA()
	{
		_0024kDA(m_owner, _0024meA(), this);
		bool result = false;
		BattleActorChar battleActorChar = _0024LeA();
		if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget))
		{
			result = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			if (charOwner._0024bGC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf))
			{
				result = false;
			}
			else if (_0024fCA(SkillFlag.SkillFlag_ChasingStrikeInevitable))
			{
				result = true;
			}
			else if (charOwner._0024bGC(FightLogicFlag.FightLogicFlag_ChasingStrikeInevitable))
			{
				result = true;
			}
			else
			{
				Fix64 fix = _0024ndA();
				Fix64 fix2 = battleActorChar._0024RfC();
				if (fix - fix2 > _0024qhA())
				{
					result = true;
				}
			}
		}
		_0024KDA(m_owner, _0024meA());
		return result;
	}

	protected void _0024bhA(BattleActorChar _1)
	{
		if (_0024DCA())
		{
			m_env._0024gQC()._0024Udd().AttackStage = AttackStage.NormalAttackStage_AttackFast;
		}
		_0024kDA(_1, m_owner, _1._0024QIC());
		_1._0024QIC()._0024GuC(m_charOwner);
		_0024KDA(_1, m_owner);
	}

	protected void _0024BhA(BattleActorChar _1)
	{
		_0024kDA(_1, m_owner, _1._0024QIC());
		_1._0024QIC()._0024huC(m_charOwner, _1: false);
		_0024KDA(_1, m_owner);
		_0024KeA();
	}

	protected virtual void _0024GuC(BattleActorBase _1)
	{
		_0024IuC(_1, AttackStage.NormalAttackStage_AttackFast);
	}

	protected virtual void _0024huC(BattleActorBase _1, bool _1)
	{
		if (_1)
		{
			_0024keA(AttackStage.NormalAttackStage_First);
		}
		else
		{
			_0024keA(AttackStage.NormalAttackStage_AttackFast);
		}
		m_skillPipeTargetList.Clear();
		m_actorIdsDodgeOnActiveSkill.Clear();
		m_skillPipeTargetList.Add(_1);
		_0024IuC(_1, AttackStage.NormalAttackStage_Fightback);
	}

	protected virtual void _0024HuC(BattleActorBase _1)
	{
		_0024IuC(_1, AttackStage.NormalAttackStage_ChasingStrikeFast);
	}

	protected virtual void _0024iuC(BattleActorBase _1)
	{
		_0024IuC(_1, AttackStage.NormalAttackStage_ChasingStrike);
	}

	protected virtual void _0024IuC(BattleActorBase _1, AttackStage _1, bool _1 = false)
	{
		m_owner._0024iab(m_owner);
		_0024KhA(_1, _1 as BattleActorChar);
		_0024keA(_1);
		_0024juC();
		ActionProcessAttackBase actionProcessAttackBase = _0024GhA(_1);
		actionProcessAttackBase.m_owner = m_owner;
		actionProcessAttackBase.m_skillId = _0024XsC();
		actionProcessAttackBase.m_changeedSign = m_changeedSkillSign;
		actionProcessAttackBase._0024mZA(_1._0024AFC());
		m_env._0024cuC(actionProcessAttackBase);
		int id = actionProcessAttackBase.m_id;
		int num = 0;
		_0024JuC(_1, 0, 0, out var _2, out var _3, _1, id, num);
		if (_2 != null && (_2.m_damageFlag & 2) != 0 && _0024DCA() && _1 != AttackStage.NormalAttackStage_AttackFast && _1 != AttackStage.NormalAttackStage_Fightback)
		{
			m_actorIdsDodgeOnActiveSkill.Add(_1._0024AFC());
		}
		AttackInfo attackInfo = new AttackInfo();
		BattleActorBase battleActorBase = (attackInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_owner));
		attackInfo.m_srcSkill = this;
		attackInfo._0024VyA(_1, _2, _3);
		m_owner._0024kgC()._0024RyA(_2);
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
		_0024ySC(0, 0);
		_0024RDA();
		_0024KeA();
		m_owner._0024Iab(m_owner);
		m_owner._0024Cab();
		_0024EeA();
	}

	protected bool _0024chA(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		FightCtx fightCtx = m_env._0024gQC()._0024Udd();
		if (fightCtx != null && fightCtx.ActiveSkill != null && fightCtx.ActiveSkill._0024ysC() == _1)
		{
			return true;
		}
		return false;
	}

	protected virtual void _0024juC()
	{
		if (_0024DCA())
		{
			m_env._0024gQC()._0024Udd().CurStage = BattleActionStage.BeforeAttack;
		}
		m_owner._0024gab(m_owner);
		m_owner._0024Cab();
		foreach (ActorBufTriggerable item in m_owner._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack))
		{
			item._0024tkC();
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			foreach (ActorBufTriggerable item2 in skillPipeTarget._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack))
			{
				item2._0024tkC();
			}
		}
		m_owner._0024Cab();
		m_owner._0024Gab(m_owner);
		_0024BDA(4);
	}

	protected virtual void _0024JuC(BattleActorBase _1, int _1, int _1, out DamageInfo _1, out HealInfo _1, AttackStage _1, int _1, int _1)
	{
		bool flag = _1 == AttackStage.NormalAttackStage_Fightback;
		bool flag2 = _1 == AttackStage.NormalAttackStage_Double;
		bool flag3 = _1 == AttackStage.NormalAttackStage_ChasingStrike || _1 == AttackStage.NormalAttackStage_ChasingStrikeFast;
		bool flag4 = _1 == AttackStage.NormalAttackStage_Double;
		_0024KuC(_1, out _1, out _1, _1, flag, flag2, flag3, flag4, _1, _1);
		if (_1 != null && !_1._0024kyA())
		{
			if ((_1.m_damageFlag & 0x10) != 0)
			{
				_0024khA();
			}
			if ((_1.m_damageFlag & 2) == 0)
			{
				_0024lhA(_1);
			}
		}
	}

	protected virtual void _0024kuC()
	{
		if (_0024DCA())
		{
			m_env._0024gQC()._0024Udd().CurStage = BattleActionStage.AfterAttack;
		}
		m_owner._0024gab(m_owner);
		m_owner._0024Cab();
		foreach (ActorBufTriggerable item in m_owner._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack))
		{
			item._0024tkC();
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			foreach (ActorBufTriggerable item2 in skillPipeTarget._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack))
			{
				item2._0024tkC();
			}
		}
		m_owner._0024Cab();
		m_owner._0024Gab(m_owner);
	}

	protected virtual void _0024KuC(BattleActorBase _1, out DamageInfo _1, out HealInfo _1, AttackStage _1, bool _1, bool _1, bool _1, bool _1, int _1, int _1)
	{
		m_owner._0024igC(this, _1);
		_1._0024IgC(this, m_owner);
		_1 = null;
		_1 = null;
		_0024CTC(_1, _1, _1, _1, _1: false, out _1, out _1);
		_0024OhA(_1, _1);
		_0024ohA(_1, _1);
		_0024nhA(_1, _1);
		m_owner._0024jgC();
		_1._0024JgC();
		if (_1 != null)
		{
			if (_1.m_shieldHeal == 0)
			{
				_0024ChA(_1, _0024ICA(), _1, _1, _1);
			}
			else
			{
				_0024ehA(_1, _1, _1);
			}
			_0024phA(_1, _1);
		}
		else
		{
			if (_1 == null)
			{
				return;
			}
			switch (_1)
			{
			case AttackStage.NormalAttackStage_AttackFast:
				_1.m_damageFlag |= 64;
				break;
			case AttackStage.NormalAttackStage_ChasingStrike:
			case AttackStage.NormalAttackStage_ChasingStrikeFast:
				_1.m_damageFlag |= 256;
				break;
			case AttackStage.NormalAttackStage_Double:
				_1.m_damageFlag |= 128;
				break;
			case AttackStage.NormalAttackStage_Fightback:
				_1.m_damageFlag |= 512;
				break;
			}
			_0024NhA(_1, _0024chA(m_charOwner), _1: false);
			_1._0024DgC(_1);
			if (_1._0024kyA())
			{
				return;
			}
			ActionProcess actionProcess = _1._0024TZA(_1, _1, _1, _1);
			if (_1._0024MFC() && actionProcess != null)
			{
				BattleActorChar battleActorChar = ((IBattleActorCharCompOwner)_1)._0024rsC()._0024ROC() as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar != null)
				{
					num = battleActorChar._0024AFC();
					num2 = battleActorChar._0024oIC();
				}
				m_owner._0024SZA(_1, _0024ICA(), _1: false, actionProcess.m_id, 0, num, num2);
				_1._0024qi(battleActorChar, _1.m_sourceInfo);
			}
		}
	}

	public static void _0024ChA(HealInfo _1, DeadType _1, bool _1 = false, int _1 = 0, int _1 = 0, bool _1 = true)
	{
		if (_1.m_destActor == null || _1.m_srcActor == null || _1.m_destActor._0024di())
		{
			return;
		}
		bool flag = false;
		_1.m_reverseHealInfo.Clear();
		List<UTuple<Fix64, BattleActorBase, int>> list = new List<UTuple<Fix64, BattleActorBase, int>>();
		foreach (ActorBufHeal2Damage item in _1.m_destActor._0024sgC<ActorBufHeal2Damage>(BufFuncType.BufFuncType_Heal2Damage))
		{
			if (item._0024zkC())
			{
				flag = true;
				Fix64 fix = (Fix64)_1.m_heal * ((Fix64)item._0024gp() / Formula.Fix64_10000);
				BattleActorBase battleActorBase = item._0024bl();
				list.Add(new UTuple<Fix64, BattleActorBase, int>(fix, battleActorBase, item._0024wK()));
			}
		}
		foreach (ActorBufHealSource2Damage item2 in _1.m_srcActor._0024sgC<ActorBufHealSource2Damage>(BufFuncType.BufFuncType_HealSource2Damage))
		{
			if (item2._0024zkC())
			{
				flag = true;
				Fix64 fix2 = (Fix64)_1.m_heal * ((Fix64)item2._0024op() / Formula.Fix64_10000);
				BattleActorBase battleActorBase2 = item2._0024bl();
				list.Add(new UTuple<Fix64, BattleActorBase, int>(fix2, battleActorBase2, item2._0024wK()));
			}
		}
		IEnumerable<ActorBufDamage2Heal> enumerable = (_1 ? _1.m_destActor._0024sgC<ActorBufDamage2Heal>(BufFuncType.BufFuncType_Damage2Heal) : null);
		foreach (UTuple<Fix64, BattleActorBase, int> item3 in list)
		{
			DamageInfo damageInfo = new DamageInfo();
			damageInfo.m_damage = (int)(long)item3.Item1;
			damageInfo.m_srcActor = item3.Item2;
			damageInfo.m_damageSign = ActorSign.ActorSign_None;
			damageInfo.m_damgeType = DamageInfo.DamageType.Absolute;
			damageInfo.m_destActor = _1.m_destActor;
			damageInfo.m_sourceInfo = new DamageSourceInfo(DamageSourceType.Buff, item3.Item3);
			if (_1)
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
					_1.m_destActor._0024eI(damageInfo, list2, _1: true);
					continue;
				}
			}
			_1.m_destActor._0024ni(damageInfo);
			ActionProcess actionProcess = _1.m_destActor._0024TZA(_1.m_destActor, damageInfo, _1, _1);
			if (_1.m_destActor._0024MFC() && actionProcess != null)
			{
				BattleActorChar battleActorChar = item3.Item2 as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar != null)
				{
					num = battleActorChar._0024AFC();
					num2 = battleActorChar._0024oIC();
				}
				_1.m_srcActor._0024SZA(_1.m_destActor, _1, _1: false, actionProcess.m_id, 0, num, num2);
				BattleActorBase srcActor = damageInfo.m_srcActor;
				_1.m_destActor._0024qi(srcActor, damageInfo.m_sourceInfo);
			}
			_1.m_reverseHealInfo.Add(damageInfo);
			if (_1.m_destActor._0024MFC())
			{
				return;
			}
		}
		if (!flag)
		{
			_0024dhA(_1, _1, _1);
		}
	}

	public static void _0024dhA(HealInfo _1, int _1 = 0, int _1 = 0)
	{
		_0024DhA(_1, _1.m_destActor.GetCurrHp(), _1.m_destActor._0024zFC());
		_1.m_destActor._0024egC(_1);
		_1.m_destActor._0024xZA(_1.m_destActor, _1, _1, _1);
	}

	protected static void _0024DhA(HealInfo _1, int _1, int _1)
	{
		int num = (_1.m_showHeal = _1.m_heal);
		if (num + _1 > _1)
		{
			if (_1.m_overHeal == 0)
			{
				_1.m_overHeal = num - (_1 - _1);
			}
			_1.m_heal = _1 - _1;
		}
	}

	public static void _0024ehA(HealInfo _1, int _1 = 0, int _1 = 0)
	{
		if (_1.m_destActor != null && _1.m_srcActor != null)
		{
			_0024EhA(_1, _1.m_destActor._0024XjC(), _1.m_destActor._0024zjC());
			_1.m_destActor._0024EgC(_1);
			_1.m_destActor._0024xZA(_1.m_destActor, _1, _1, _1);
		}
	}

	protected static void _0024EhA(HealInfo _1, int _1, int _1)
	{
		if ((_1.m_showShieldHeal = _1.m_shieldHeal) + _1 > _1)
		{
			_1.m_shieldHeal = _1 - _1;
		}
	}

	protected ActionProcessNormalAttack _0024fhA()
	{
		return ProcessFactory._0024QZA<ActionProcessNormalAttack>(ProcessType.ProcessType_NormalAttack);
	}

	protected ActionProcessNormalAttackFast _0024FhA()
	{
		return ProcessFactory._0024QZA<ActionProcessNormalAttackFast>(ProcessType.ProcessType_NormalAttackFast);
	}

	protected ActionProcessNormalDoubleHit _0024ghA()
	{
		return ProcessFactory._0024QZA<ActionProcessNormalDoubleHit>(ProcessType.ProcessType_NormalDoubleHit);
	}

	protected virtual void _0024luC(int _1, int _1, BattleActorBase _1, DamageInfo _1, HealInfo _1, bool _1 = false)
	{
	}

	protected ActionProcessAttackBase _0024GhA(AttackStage _1)
	{
		return _1 switch
		{
			AttackStage.NormalAttackStage_First => (ActionProcessAttackBase)_0024fhA(), 
			AttackStage.NormalAttackStage_Double => _0024ghA(), 
			AttackStage.NormalAttackStage_Fightback => _0024ihA(), 
			AttackStage.NormalAttackStage_ChasingStrike => _0024hhA(), 
			AttackStage.NormalAttackStage_ChasingStrikeFast => _0024HhA(), 
			AttackStage.NormalAttackStage_AttackFast => _0024FhA(), 
			_ => throw new ArgumentOutOfRangeException("attackStage", _1, null), 
		};
	}

	protected ActionProcessNormalChasingStrike _0024hhA()
	{
		return ProcessFactory._0024QZA<ActionProcessNormalChasingStrike>(ProcessType.ProcessType_NormalChasingStrike);
	}

	protected ActionProcessNormalChasingStrikeFast _0024HhA()
	{
		return ProcessFactory._0024QZA<ActionProcessNormalChasingStrikeFast>(ProcessType.ProcessType_NormalChasingStrikeFast);
	}

	protected ActionProcessNormalFightBack _0024ihA()
	{
		return ProcessFactory._0024QZA<ActionProcessNormalFightBack>(ProcessType.ProcessType_NormalFightBack);
	}

	protected ActionProcessCooperateProcess _0024IhA()
	{
		return ProcessFactory._0024QZA<ActionProcessCooperateProcess>(ProcessType.ProcessType_CooperateAttack);
	}

	protected void _0024jhA(BattleActorBase _1, SkillFuncType _1, AttackStage _1, int _1, bool _1, bool _1)
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_NoramalAttack, (int)_1, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0);
		_1._0024sFC(logicEventDefault);
	}

	protected void _0024JhA(SkillFuncType _1, AttackStage _1, int _1, bool _1, bool _1)
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_NoramalAttack, (int)_1, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0);
		m_env._0024DuC(logicEventDefault);
	}

	protected void _0024khA()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_KillTarget);
		m_env._0024DuC(logicEventDefault);
	}

	protected void _0024KhA(AttackStage _1, BattleActorChar _1)
	{
		LogicEventAttack logicEventAttack = new LogicEventAttack(_1, _1);
		m_env._0024DuC(logicEventAttack);
	}

	protected void _0024lhA(DamageInfo _1)
	{
		LogicEventDamage logicEventDamage = new LogicEventDamage(_1);
		m_env._0024DuC(logicEventDamage);
	}

	protected void _0024LhA(HealInfo _1)
	{
		LogicEventHeal logicEventHeal = new LogicEventHeal(_1);
		m_env._0024DuC(logicEventHeal);
	}

	public void _0024mhA(BattleActorBase _1, out int _1, out int _1, out int _1, out int _1, out bool _1, out bool _1, out bool _1, out bool _1, out bool _1, out bool _1, out bool _1)
	{
		m_env._0024gQC()._0024qfd(_1: true);
		try
		{
			_1 = 0;
			_1 = 0;
			_1 = 0;
			_1 = 0;
			_1 = false;
			_1 = false;
			_1 = false;
			_1 = false;
			_1 = false;
			_1 = false;
			m_skillPipeTargetList.Clear();
			m_skillPipeTargetList.Add(_1);
			_1 = _1._0024sfC() >= Formula.Fix64_10000;
			int num = m_owner.GetCurrHp();
			int num2 = _1.GetCurrHp();
			_1 = _0024YGA();
			DamageInfo _2;
			HealInfo _3;
			DamageInfo _4;
			HealInfo _5;
			if (_1)
			{
				if (_1._0024thC(_1._0024jhC()) is ActorSkillNormalAttackBase actorSkillNormalAttackBase)
				{
					actorSkillNormalAttackBase._0024MhA(m_owner, _1: false, _1: false, _1: false, _1: false, _1: true, out _2, out _3);
					if (_2 != null)
					{
						_1 += _2.m_damage;
						num -= _2.m_damage;
						_1 = _2.m_signRestraint > 0;
					}
					if (_3 != null)
					{
						_1 += _3.m_heal;
						num += _3.m_heal;
					}
					if (num > 0)
					{
						_0024MhA(_1, _1: true, _1: true, _1: false, _1: false, _1: true, out _4, out _5);
						if (_4 != null)
						{
							_1 += _4.m_damage;
							num2 -= _4.m_damage;
							_1 = _4.m_signRestraint > 0;
						}
						if (_5 != null)
						{
							_1 += _5.m_heal;
							num2 += _5.m_heal;
						}
					}
				}
			}
			else
			{
				_0024MhA(_1, _1: false, _1: true, _1: false, _1: false, _1: true, out _4, out _5);
				if (_4 != null)
				{
					_1 += _4.m_damage;
					num2 -= _4.m_damage;
					_1 = _4.m_signRestraint > 0;
				}
				if (_5 != null)
				{
					_1 += _5.m_heal;
					num2 += _5.m_heal;
				}
				_1 = _0024zGA();
				if (_1)
				{
					_0024MhA(_1, _1: false, _1: true, _1: true, _1: false, _1: true, out _4, out _5);
					if (_4 != null)
					{
						_1 += _4.m_damage;
						num2 -= _4.m_damage;
						_1 = _4.m_signRestraint > 0;
					}
					if (_5 != null)
					{
						_1 += _5.m_heal;
						num2 += _5.m_heal;
					}
				}
				if (num2 > 0)
				{
					bool flag = _0024ZGA();
					if (flag)
					{
						_1 = true;
						_0024MhA(_1, _1: false, _1: true, _1: false, _1: true, _1: true, out _4, out _5);
						if (_4 != null)
						{
							_1 += _4.m_damage;
							num2 -= _4.m_damage;
							_1 = _4.m_signRestraint > 0;
						}
						if (_5 != null)
						{
							_1 += _5.m_heal;
							num2 += _5.m_heal;
						}
					}
					if (num2 > 0)
					{
						_1 = _0024ahA();
						if (_1 && _1._0024thC(_1._0024jhC()) is ActorSkillNormalAttackBase actorSkillNormalAttackBase2)
						{
							actorSkillNormalAttackBase2._0024MhA(m_owner, _1: true, _1: false, _1: false, _1: false, _1: true, out _2, out _3);
							if (_2 != null)
							{
								_1 += _2.m_damage;
								num -= _2.m_damage;
								_1 = _2.m_signRestraint > 0;
							}
							if (_3 != null)
							{
								_1 += _3.m_heal;
								num += _3.m_heal;
							}
						}
						if (!((num <= 0) | flag))
						{
							_1 = _0024AhA() || _0024ZGA();
							if (_1)
							{
								_0024MhA(_1, _1: false, _1: true, _1: false, _1: true, _1: true, out _4, out _5);
								if (_4 != null)
								{
									_1 += _4.m_damage;
									_1 = _4.m_signRestraint > 0;
								}
								if (_5 != null)
								{
									_1 += _5.m_heal;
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
			m_env._0024gQC()._0024qfd(_1: false);
		}
	}

	public virtual void _0024CTC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, out DamageInfo _1, out HealInfo _1)
	{
		_1 = null;
		_1 = null;
		BattleActorBase currentCalcAttackTarget = m_currentCalcAttackTarget;
		m_currentCalcAttackTarget = _1;
		try
		{
			switch (_0024LuC())
			{
			case SkillDamageType.SkillDamageType_None:
			case SkillDamageType.SkillDamageType_Physic:
				_1 = _0024wCA(_1, _1, _1, _1, _1);
				break;
			case SkillDamageType.SkillDamageType_Magic:
				_1 = _0024WCA(_1, _1, _1, _1, _1);
				break;
			case SkillDamageType.SkillDamageType_Absolute:
				_1 = _0024xCA(_1, _1, _1, _1, _1);
				break;
			case SkillDamageType.SkillDamageType_Heal:
				_1 = _0024ZCA(_1);
				break;
			case SkillDamageType.SkillDamageType_ShieldHeal:
				_1 = _0024adA(_1);
				break;
			case SkillDamageType.SkillDamageType_KillMe:
				_1 = _0024yCA(_1);
				break;
			case SkillDamageType.SkillDamageType_SpecialAbsolute:
				_1 = _0024XCA(_1);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (_1 != null && DirectSrcBuf != null && DirectSrcBuf._0024Ul(FightLogicFlag.FightLogicFlag_DamageIgnoreShield))
			{
				_1.m_isIgnoreShield = true;
			}
			_0024PhA(_1);
			m_changeedDamageType = null;
			if (m_skillProxy != null)
			{
				m_skillProxy._0024fuC(_1, _1, _1, _1, _1, _1, _1);
			}
		}
		finally
		{
			m_currentCalcAttackTarget = currentCalcAttackTarget;
		}
	}

	public void _0024MhA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, bool _1, out DamageInfo _1, out HealInfo _1)
	{
		_0024CTC(_1, _1, _1, _1, _1, out _1, out _1);
		_0024NhA(_1, _1, _1: true);
		if (_1 != null && _1.m_damage > 0 && _1 is BattleActorChar battleActorChar && battleActorChar._0024VjC() && !battleActorChar._0024wjC())
		{
			battleActorChar._0024JJC()._0024RrC(_1);
		}
	}

	public void _0024nhA(BattleActorBase _1, DamageInfo _1)
	{
		if (_1 == null || !_0024DCA())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024ugC(_0024iP))
		{
			if (item._0024zkC() && item is IActorBufModifyDamageValueBySkillCanBeATriggerSrc actorBufModifyDamageValueBySkillCanBeATriggerSrc)
			{
				_1.m_damage = actorBufModifyDamageValueBySkillCanBeATriggerSrc._0024JlC(_1.m_damage);
			}
		}
	}

	protected void _0024NhA(DamageInfo _1, bool _1, bool _1)
	{
		if (_1 != null && m_env != null)
		{
			m_env._0024gQC()._0024Gdd(m_charOwner, this, _1, _1, _1);
		}
	}

	public void _0024ohA(BattleActorBase _1, DamageInfo _1)
	{
		if (_1 == null || !_0024DCA())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024sgC<ActorBufBase>(BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent))
		{
			if (item._0024zkC())
			{
				((ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)item)._0024gS(_1.m_damage);
			}
		}
	}

	protected void _0024OhA(BattleActorBase _1, HealInfo _1)
	{
		if (_1 != null && _0024DCA())
		{
			_1.m_overHeal = 0;
			if (_1.m_heal + _1.GetCurrHp() > _1._0024zFC())
			{
				_1.m_overHeal = _1.m_heal - (_1._0024zFC() - _1.GetCurrHp());
			}
		}
	}

	protected void _0024phA(BattleActorBase _1, HealInfo _1)
	{
		if (_1 == null || !_1._0024lyA() || !_0024DCA())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024TgC(_0024IP))
		{
			if (item._0024zkC() && item is IActorBufTriggerOnOverHeal actorBufTriggerOnOverHeal)
			{
				actorBufTriggerOnOverHeal._0024smC(_1.m_overHeal);
			}
		}
	}

	private void _0024PhA(DamageInfo _1)
	{
		if (_1 != null && DirectSrcBuf != null && DirectSrcBuf._0024Ul(FightLogicFlag.FightLogicFlag_IsGuardAttack))
		{
			_1.m_isFromGuardAttack = true;
		}
	}

	public virtual SkillDamageType _0024LuC()
	{
		if (m_damageType.HasValue)
		{
			return m_damageType.Value;
		}
		using (IEnumerator<ActorBufAttackTypeExchange> enumerator = m_owner._0024sgC<ActorBufAttackTypeExchange>(BufFuncType.BufFuncType_AttackTypeExchange).GetEnumerator())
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

	protected Fix64 _0024qhA()
	{
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataConfigableConst(1).Value);
	}

	protected Fix64 _0024QhA()
	{
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataConfigableConst(2).Value);
	}

	public bool _0024rhA()
	{
		return m_skillPipeAttackFast;
	}
}
