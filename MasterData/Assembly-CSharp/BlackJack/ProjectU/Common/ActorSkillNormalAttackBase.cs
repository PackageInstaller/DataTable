using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNormalAttackBase : ActorSkillBase
{
	private static readonly List<BufFuncType> _0024NP = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_SkillCanBeATrigerSrcFinalDamageMult,
		BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill
	};

	protected bool m_skillPipeAttackFast;

	protected bool m_skillPipeDoubleHit;

	protected bool m_skillPipeChasingStrikeFast;

	private static List<BufFuncType> _0024oP = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverHealPercent,
		BufFuncType.BufFuncType_ShieldHeal4SelfOnOverHeal
	};

	public ActorSkillNormalAttackBase(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024OoC()
	{
		return m_charOwner._0024UeC() == this;
	}

	protected override void _0024UoC()
	{
		foreach (BattleActorChar skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget._0024PeC())
			{
				_0024EDA(skillPipeTarget);
				break;
			}
		}
		_0024EDA(m_charOwner);
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		_0024bhA(_1, _1, _1);
	}

	protected void _0024bhA(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_skillPipeTargetList.Count == 0)
		{
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)_0024oeA();
		if (battleActorChar != null)
		{
			if (battleActorChar._0024QbC())
			{
				return;
			}
			m_skillPipeAttackFast = _0024BhA();
		}
		if (m_skillPipeAttackFast)
		{
			m_processSkillHead.m_isTriggerAttackFast = true;
			_0024ehA(_0024NeA());
			if (!_0024iCA())
			{
				_0024qDA();
				m_processSkillHead.m_isTriggerFightBack = true;
				_0024JPC(_0024NeA(), _1: true);
			}
		}
		else
		{
			_0024pDA();
			_0024PDA(_1: true);
			_0024qDA();
			if (!_0024iCA())
			{
				m_skillPipeChasingStrikeFast = _0024ChA();
				if (m_skillPipeChasingStrikeFast)
				{
					m_skillPipeDoubleHit = false;
					m_processSkillHead.m_isTriggerChasingStrikeFast = true;
				}
				else
				{
					m_skillPipeDoubleHit = _0024chA();
					if (m_skillPipeDoubleHit)
					{
						m_processSkillHead.m_isTriggerDoubleHit = true;
					}
				}
				_0024lPC(_0024oeA(), AttackStage.NormalAttackStage_First, m_skillPipeDoubleHit);
				if (m_skillPipeDoubleHit)
				{
					_0024lPC(_0024oeA(), AttackStage.NormalAttackStage_Double);
				}
				if (m_skillPipeChasingStrikeFast)
				{
					_0024kPC(_0024oeA());
				}
				if (!_0024iCA() && !_0024NeA()._0024QbC())
				{
					if (!m_skillPipeAttackFast && _0024dhA())
					{
						m_processSkillHead.m_isTriggerFightBack = true;
						_0024EhA(_0024NeA());
						if (_0024iCA() || _0024NeA()._0024QbC())
						{
							goto IL_01a0;
						}
					}
					if (!m_skillPipeChasingStrikeFast && _0024DhA())
					{
						m_processSkillHead.m_isTriggerChasingStrike = true;
						_0024KPC(_0024oeA());
					}
				}
			}
		}
		goto IL_01a0;
		IL_01a0:
		if (!_0024iCA() && !_0024NeA()._0024QbC())
		{
			_0024PDA(_1: false);
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_skillPipeAttackFast = false;
		m_skillPipeDoubleHit = false;
		m_skillPipeChasingStrikeFast = false;
	}

	protected bool _0024BhA()
	{
		BattleActorChar battleActorChar = (BattleActorChar)_0024oeA();
		if (battleActorChar == null)
		{
			return false;
		}
		_0024mDA(battleActorChar, m_owner, battleActorChar._0024UeC());
		bool flag = true;
		if (!_0024dhA())
		{
			flag = false;
		}
		else if (m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_FightBackDisableTarget))
		{
			flag = false;
		}
		else
		{
			BattleActorChar battleActorChar2 = _0024NeA();
			if (!m_owner._0024Hi() && !battleActorChar2._0024Hi())
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(m_owner._0024ibC());
				bool num = careerShowInfo != null && !careerShowInfo.IsMelee;
				bool flag2 = ConfigDataLoader.Instance.GetCareerShowInfo(battleActorChar2._0024ibC())?.IsMelee ?? false;
				if (num & flag2)
				{
					Grid2D grid2D = ((battleActorChar2 != m_cooperateDefender) ? battleActorChar2._0024pbC() : m_cooperateDefenderTarget._0024pbC());
					if (Grid2D._0024YEb(m_owner._0024pbC(), grid2D) == 1)
					{
						flag = true;
						goto IL_0104;
					}
				}
			}
			flag = (battleActorChar2._0024FcC(FightLogicFlag.FightLogicFlag_FightBackFast) ? true : false);
		}
		goto IL_0104;
		IL_0104:
		_0024MDA(battleActorChar, m_owner);
		return flag;
	}

	protected bool _0024chA()
	{
		_0024mDA(m_owner, _0024oeA(), this);
		bool result = false;
		if (m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_DoubleHitDisableSelf))
		{
			result = false;
		}
		else
		{
			BattleActorChar battleActorChar = _0024NeA();
			if (battleActorChar != null && battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_DoubleHitDisableTarget))
			{
				result = false;
			}
			else if (_0024HCA(SkillFlag.SkillFlag_DoubleHitInevitable))
			{
				result = true;
			}
			else if (m_charOwner._0024FcC(FightLogicFlag.FightLogicFlag_DoubleHit))
			{
				result = true;
			}
		}
		_0024MDA(m_owner, _0024oeA());
		return result;
	}

	protected bool _0024ChA()
	{
		_0024mDA(m_owner, _0024NeA(), this);
		bool result = false;
		BattleActorChar battleActorChar = _0024NeA();
		if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget))
		{
			result = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			if (charOwner._0024FcC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf))
			{
				result = false;
			}
			else if (charOwner._0024FcC(FightLogicFlag.FightLogicFlag_ChasingStrikeFast))
			{
				result = true;
			}
			else
			{
				Fix64 fix = _0024PdA();
				Fix64 fix2 = battleActorChar._0024VAC();
				if (fix - fix2 > _0024ThA())
				{
					result = true;
				}
			}
		}
		_0024MDA(m_owner, _0024oeA());
		return result;
	}

	protected bool _0024dhA()
	{
		BattleActorChar battleActorChar = _0024NeA();
		ActorSkillBase actorSkillBase = battleActorChar._0024UeC();
		if (actorSkillBase == null)
		{
			return false;
		}
		List<BattleGridInfo4Select> list = null;
		list = ((m_cooperateDefender == null) ? actorSkillBase._0024MOC(battleActorChar._0024WbC(), _1: true) : actorSkillBase._0024MOC(m_cooperateDefenderTarget._0024WbC(), _1: true));
		bool flag = false;
		_0024mDA(battleActorChar, m_owner, battleActorChar._0024UeC());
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
		else if (_0024HCA(SkillFlag.SkillFlag_FightBackDisableTarget))
		{
			flag2 = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			flag2 = !charOwner._0024FcC(FightLogicFlag.FightLogicFlag_FightBackDisableTarget) && !battleActorChar._0024gcC(false, true) && !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_NearDeath) && !battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_FightBackDisableSelf) && ((charOwner != m_env._0024JmC()._0024GAd()) ? true : false);
		}
		_0024MDA(battleActorChar, m_owner);
		return flag2;
	}

	protected bool _0024DhA()
	{
		_0024mDA(m_owner, _0024oeA(), this);
		bool result = false;
		BattleActorChar battleActorChar = _0024NeA();
		if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableTarget))
		{
			result = false;
		}
		else
		{
			BattleActorChar charOwner = m_charOwner;
			if (charOwner._0024FcC(FightLogicFlag.FightLogicFlag_ChasingStrikeDisableSelf))
			{
				result = false;
			}
			else if (_0024HCA(SkillFlag.SkillFlag_ChasingStrikeInevitable))
			{
				result = true;
			}
			else if (charOwner._0024FcC(FightLogicFlag.FightLogicFlag_ChasingStrikeInevitable))
			{
				result = true;
			}
			else
			{
				Fix64 fix = _0024PdA();
				Fix64 fix2 = battleActorChar._0024VAC();
				if (fix - fix2 > _0024thA())
				{
					result = true;
				}
			}
		}
		_0024MDA(m_owner, _0024oeA());
		return result;
	}

	protected void _0024ehA(BattleActorChar _1)
	{
		if (_0024gCA())
		{
			m_env._0024JmC()._0024SYC().AttackStage = AttackStage.NormalAttackStage_AttackFast;
		}
		_0024mDA(_1, m_owner, _1._0024UeC());
		_1._0024UeC()._0024jPC(m_charOwner);
		_0024MDA(_1, m_owner);
	}

	protected void _0024EhA(BattleActorChar _1)
	{
		_0024mDA(_1, m_owner, _1._0024UeC());
		_1._0024UeC()._0024JPC(m_charOwner, _1: false);
		_0024MDA(_1, m_owner);
		_0024MeA();
	}

	protected virtual void _0024jPC(BattleActorBase _1)
	{
		_0024lPC(_1, AttackStage.NormalAttackStage_AttackFast);
	}

	protected virtual void _0024JPC(BattleActorBase _1, bool _1)
	{
		if (_1)
		{
			_0024meA(AttackStage.NormalAttackStage_First);
		}
		else
		{
			_0024meA(AttackStage.NormalAttackStage_AttackFast);
		}
		m_skillPipeTargetList.Clear();
		m_actorIdsDodgeOnActiveSkill.Clear();
		m_skillPipeTargetList.Add(_1);
		_0024lPC(_1, AttackStage.NormalAttackStage_Fightback);
	}

	protected virtual void _0024kPC(BattleActorBase _1)
	{
		_0024lPC(_1, AttackStage.NormalAttackStage_ChasingStrikeFast);
	}

	protected virtual void _0024KPC(BattleActorBase _1)
	{
		_0024lPC(_1, AttackStage.NormalAttackStage_ChasingStrike);
	}

	protected virtual void _0024lPC(BattleActorBase _1, AttackStage _1, bool _1 = false)
	{
		m_owner._0024Gab(m_owner);
		_0024NhA(_1, _1 as BattleActorChar);
		_0024meA(_1);
		_0024LPC();
		ActionProcessAttackBase actionProcessAttackBase = _0024JhA(_1);
		actionProcessAttackBase.m_owner = m_owner;
		actionProcessAttackBase.m_skillId = _0024AoC();
		actionProcessAttackBase.m_changeedSign = m_changeedSkillSign;
		actionProcessAttackBase._0024KZA(_1._0024EbC());
		m_env._0024FPC(actionProcessAttackBase);
		int id = actionProcessAttackBase.m_id;
		int num = 0;
		_0024mPC(_1, 0, 0, out var _2, out var _3, _1, id, num);
		if (_2 != null && (_2.m_damageFlag & 2) != 0 && _0024gCA() && _1 != AttackStage.NormalAttackStage_AttackFast && _1 != AttackStage.NormalAttackStage_Fightback)
		{
			m_actorIdsDodgeOnActiveSkill.Add(_1._0024EbC());
		}
		AttackInfo attackInfo = new AttackInfo();
		BattleActorBase battleActorBase = (attackInfo.m_srcActor = ((SrcBufActor != null) ? SrcBufActor : m_owner));
		attackInfo.m_srcSkill = this;
		attackInfo._0024uyA(_1, _2, _3);
		m_owner._0024OBC()._0024qyA(_2);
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
		_0024BOC(0, 0);
		_0024TDA();
		_0024MeA();
		m_owner._0024hab(m_owner);
		m_owner._0024bab();
		_0024GeA();
	}

	protected bool _0024fhA(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		FightCtx fightCtx = m_env._0024JmC()._0024SYC();
		if (fightCtx != null && fightCtx.ActiveSkill != null && fightCtx.ActiveSkill._0024boC() == _1)
		{
			return true;
		}
		return false;
	}

	protected virtual void _0024LPC()
	{
		if (_0024gCA())
		{
			m_env._0024JmC()._0024SYC().CurStage = BattleActionStage.BeforeAttack;
		}
		m_owner._0024Eab(m_owner);
		m_owner._0024bab();
		foreach (ActorBufTriggerable item in m_owner._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack))
		{
			item._0024WFC();
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			foreach (ActorBufTriggerable item2 in skillPipeTarget._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfBeforeAttack))
			{
				item2._0024WFC();
			}
		}
		m_owner._0024bab();
		m_owner._0024fab(m_owner);
		_0024eDA(4);
	}

	protected virtual void _0024mPC(BattleActorBase _1, int _1, int _1, out DamageInfo _1, out HealInfo _1, AttackStage _1, int _1, int _1)
	{
		bool flag = _1 == AttackStage.NormalAttackStage_Fightback;
		bool flag2 = _1 == AttackStage.NormalAttackStage_Double;
		bool flag3 = _1 == AttackStage.NormalAttackStage_ChasingStrike || _1 == AttackStage.NormalAttackStage_ChasingStrikeFast;
		bool flag4 = _1 == AttackStage.NormalAttackStage_Double;
		_0024nPC(_1, out _1, out _1, _1, flag, flag2, flag3, flag4, _1, _1);
		if (_1 != null && !_1._0024IyA())
		{
			if ((_1.m_damageFlag & 0x10) != 0)
			{
				_0024nhA();
			}
			if ((_1.m_damageFlag & 2) == 0)
			{
				_0024ohA(_1);
			}
		}
	}

	protected virtual void _0024MPC()
	{
		if (_0024gCA())
		{
			m_env._0024JmC()._0024SYC().CurStage = BattleActionStage.AfterAttack;
		}
		m_owner._0024Eab(m_owner);
		m_owner._0024bab();
		foreach (ActorBufTriggerable item in m_owner._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack))
		{
			item._0024WFC();
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			foreach (ActorBufTriggerable item2 in skillPipeTarget._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_AttachBuf4SelfAfterAttack))
			{
				item2._0024WFC();
			}
		}
		m_owner._0024bab();
		m_owner._0024fab(m_owner);
	}

	protected virtual void _0024nPC(BattleActorBase _1, out DamageInfo _1, out HealInfo _1, AttackStage _1, bool _1, bool _1, bool _1, bool _1, int _1, int _1)
	{
		m_owner._0024MBC(this, _1);
		_1._0024nBC(this, m_owner);
		_1 = null;
		_1 = null;
		_0024gpC(_1, _1, _1, _1, _1: false, out _1, out _1);
		_0024RhA(_1, _1);
		_0024rhA(_1, _1);
		_0024qhA(_1, _1);
		m_owner._0024NBC();
		_1._0024oBC();
		if (_1 != null)
		{
			if (_1.m_shieldHeal == 0)
			{
				_0024FhA(_1, _0024lCA(), _1, _1, _1);
			}
			else
			{
				_0024hhA(_1, _1, _1);
			}
			_0024shA(_1, _1);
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
			_0024QhA(_1, _0024fhA(m_charOwner), _1: false);
			_1._0024HBC(_1);
			if (_1._0024IyA())
			{
				return;
			}
			ActionProcess actionProcess = _1._0024sZA(_1, _1, _1, _1);
			if (_1._0024QbC() && actionProcess != null)
			{
				BattleActorChar battleActorChar = ((IBattleActorCharCompOwner)_1)._0024uNC()._0024vkC() as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar != null)
				{
					num = battleActorChar._0024EbC();
					num2 = battleActorChar._0024seC();
				}
				m_owner._0024rZA(_1, _0024lCA(), _1: false, actionProcess.m_id, 0, num, num2);
				_1._0024qi(battleActorChar, _1.m_sourceInfo);
			}
		}
	}

	public static void _0024FhA(HealInfo _1, DeadType _1, bool _1 = false, int _1 = 0, int _1 = 0, bool _1 = true)
	{
		if (_1.m_destActor == null || _1.m_srcActor == null || _1.m_destActor._0024Ci())
		{
			return;
		}
		bool flag = false;
		_1.m_reverseHealInfo.Clear();
		List<UTuple<Fix64, BattleActorBase, int>> list = new List<UTuple<Fix64, BattleActorBase, int>>();
		foreach (ActorBufHeal2Damage item in _1.m_destActor._0024WBC<ActorBufHeal2Damage>(BufFuncType.BufFuncType_Heal2Damage))
		{
			if (item._0024CgC())
			{
				flag = true;
				Fix64 fix = (Fix64)_1.m_heal * ((Fix64)item._0024gp() / Formula.Fix64_10000);
				BattleActorBase battleActorBase = item._0024bl();
				list.Add(new UTuple<Fix64, BattleActorBase, int>(fix, battleActorBase, item._0024wK()));
			}
		}
		foreach (ActorBufHealSource2Damage item2 in _1.m_srcActor._0024WBC<ActorBufHealSource2Damage>(BufFuncType.BufFuncType_HealSource2Damage))
		{
			if (item2._0024CgC())
			{
				flag = true;
				Fix64 fix2 = (Fix64)_1.m_heal * ((Fix64)item2._0024op() / Formula.Fix64_10000);
				BattleActorBase battleActorBase2 = item2._0024bl();
				list.Add(new UTuple<Fix64, BattleActorBase, int>(fix2, battleActorBase2, item2._0024wK()));
			}
		}
		IEnumerable<ActorBufDamage2Heal> enumerable = (_1 ? _1.m_destActor._0024WBC<ActorBufDamage2Heal>(BufFuncType.BufFuncType_Damage2Heal) : null);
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
			ActionProcess actionProcess = _1.m_destActor._0024sZA(_1.m_destActor, damageInfo, _1, _1);
			if (_1.m_destActor._0024QbC() && actionProcess != null)
			{
				BattleActorChar battleActorChar = item3.Item2 as BattleActorChar;
				int num = 0;
				int num2 = 0;
				if (battleActorChar != null)
				{
					num = battleActorChar._0024EbC();
					num2 = battleActorChar._0024seC();
				}
				_1.m_srcActor._0024rZA(_1.m_destActor, _1, _1: false, actionProcess.m_id, 0, num, num2);
				BattleActorBase srcActor = damageInfo.m_srcActor;
				_1.m_destActor._0024qi(srcActor, damageInfo.m_sourceInfo);
			}
			_1.m_reverseHealInfo.Add(damageInfo);
			if (_1.m_destActor._0024QbC())
			{
				return;
			}
		}
		if (!flag)
		{
			_0024ghA(_1, _1, _1);
		}
	}

	public static void _0024ghA(HealInfo _1, int _1 = 0, int _1 = 0)
	{
		_0024GhA(_1, _1.m_destActor.GetCurrHp(), _1.m_destActor._0024dBC());
		_1.m_destActor._0024IBC(_1);
		_1.m_destActor._0024VZA(_1.m_destActor, _1, _1, _1);
	}

	protected static void _0024GhA(HealInfo _1, int _1, int _1)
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

	public static void _0024hhA(HealInfo _1, int _1 = 0, int _1 = 0)
	{
		if (_1.m_destActor != null && _1.m_srcActor != null)
		{
			_0024HhA(_1, _1.m_destActor._0024BfC(), _1.m_destActor._0024dfC());
			_1.m_destActor._0024jBC(_1);
			_1.m_destActor._0024VZA(_1.m_destActor, _1, _1, _1);
		}
	}

	protected static void _0024HhA(HealInfo _1, int _1, int _1)
	{
		if ((_1.m_showShieldHeal = _1.m_shieldHeal) + _1 > _1)
		{
			_1.m_shieldHeal = _1 - _1;
		}
	}

	protected ActionProcessNormalAttack _0024ihA()
	{
		return ProcessFactory._0024pZA<ActionProcessNormalAttack>(ProcessType.ProcessType_NormalAttack);
	}

	protected ActionProcessNormalAttackFast _0024IhA()
	{
		return ProcessFactory._0024pZA<ActionProcessNormalAttackFast>(ProcessType.ProcessType_NormalAttackFast);
	}

	protected ActionProcessNormalDoubleHit _0024jhA()
	{
		return ProcessFactory._0024pZA<ActionProcessNormalDoubleHit>(ProcessType.ProcessType_NormalDoubleHit);
	}

	protected virtual void _0024NPC(int _1, int _1, BattleActorBase _1, DamageInfo _1, HealInfo _1, bool _1 = false)
	{
	}

	protected ActionProcessAttackBase _0024JhA(AttackStage _1)
	{
		return _1 switch
		{
			AttackStage.NormalAttackStage_First => (ActionProcessAttackBase)_0024ihA(), 
			AttackStage.NormalAttackStage_Double => _0024jhA(), 
			AttackStage.NormalAttackStage_Fightback => _0024lhA(), 
			AttackStage.NormalAttackStage_ChasingStrike => _0024khA(), 
			AttackStage.NormalAttackStage_ChasingStrikeFast => _0024KhA(), 
			AttackStage.NormalAttackStage_AttackFast => _0024IhA(), 
			_ => throw new ArgumentOutOfRangeException("attackStage", _1, null), 
		};
	}

	protected ActionProcessNormalChasingStrike _0024khA()
	{
		return ProcessFactory._0024pZA<ActionProcessNormalChasingStrike>(ProcessType.ProcessType_NormalChasingStrike);
	}

	protected ActionProcessNormalChasingStrikeFast _0024KhA()
	{
		return ProcessFactory._0024pZA<ActionProcessNormalChasingStrikeFast>(ProcessType.ProcessType_NormalChasingStrikeFast);
	}

	protected ActionProcessNormalFightBack _0024lhA()
	{
		return ProcessFactory._0024pZA<ActionProcessNormalFightBack>(ProcessType.ProcessType_NormalFightBack);
	}

	protected ActionProcessCooperateProcess _0024LhA()
	{
		return ProcessFactory._0024pZA<ActionProcessCooperateProcess>(ProcessType.ProcessType_CooperateAttack);
	}

	protected void _0024mhA(BattleActorBase _1, SkillFuncType _1, AttackStage _1, int _1, bool _1, bool _1)
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_NoramalAttack, (int)_1, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0);
		_1._0024wbC(logicEventDefault);
	}

	protected void _0024MhA(SkillFuncType _1, AttackStage _1, int _1, bool _1, bool _1)
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_NoramalAttack, (int)_1, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0);
		m_env._0024hPC(logicEventDefault);
	}

	protected void _0024nhA()
	{
		LogicEventDefault logicEventDefault = new LogicEventDefault(LogicEventCategory.LogicEventCategory_Skill, LogicEventIDDefine.LogicEventIDDefine_KillTarget);
		m_env._0024hPC(logicEventDefault);
	}

	protected void _0024NhA(AttackStage _1, BattleActorChar _1)
	{
		LogicEventAttack logicEventAttack = new LogicEventAttack(_1, _1);
		m_env._0024hPC(logicEventAttack);
	}

	protected void _0024ohA(DamageInfo _1)
	{
		LogicEventDamage logicEventDamage = new LogicEventDamage(_1);
		m_env._0024hPC(logicEventDamage);
	}

	protected void _0024OhA(HealInfo _1)
	{
		LogicEventHeal logicEventHeal = new LogicEventHeal(_1);
		m_env._0024hPC(logicEventHeal);
	}

	public void _0024phA(BattleActorBase _1, out int _1, out int _1, out int _1, out int _1, out bool _1, out bool _1, out bool _1, out bool _1, out bool _1, out bool _1, out bool _1)
	{
		m_env._0024JmC()._0024oAd(_1: true);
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
			_1 = _1._0024wAC() >= Formula.Fix64_10000;
			int num = m_owner.GetCurrHp();
			int num2 = _1.GetCurrHp();
			_1 = _0024BhA();
			DamageInfo _2;
			HealInfo _3;
			DamageInfo _4;
			HealInfo _5;
			if (_1)
			{
				if (_1._0024XCC(_1._0024NCC()) is ActorSkillNormalAttackBase actorSkillNormalAttackBase)
				{
					actorSkillNormalAttackBase._0024PhA(m_owner, _1: false, _1: false, _1: false, _1: false, _1: true, out _2, out _3);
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
						_0024PhA(_1, _1: true, _1: true, _1: false, _1: false, _1: true, out _4, out _5);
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
				_0024PhA(_1, _1: false, _1: true, _1: false, _1: false, _1: true, out _4, out _5);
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
				_1 = _0024chA();
				if (_1)
				{
					_0024PhA(_1, _1: false, _1: true, _1: true, _1: false, _1: true, out _4, out _5);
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
					bool flag = _0024ChA();
					if (flag)
					{
						_1 = true;
						_0024PhA(_1, _1: false, _1: true, _1: false, _1: true, _1: true, out _4, out _5);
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
						_1 = _0024dhA();
						if (_1 && _1._0024XCC(_1._0024NCC()) is ActorSkillNormalAttackBase actorSkillNormalAttackBase2)
						{
							actorSkillNormalAttackBase2._0024PhA(m_owner, _1: true, _1: false, _1: false, _1: false, _1: true, out _2, out _3);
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
							_1 = _0024DhA() || _0024ChA();
							if (_1)
							{
								_0024PhA(_1, _1: false, _1: true, _1: false, _1: true, _1: true, out _4, out _5);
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
			m_env._0024JmC()._0024oAd(_1: false);
		}
	}

	public virtual void _0024gpC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, out DamageInfo _1, out HealInfo _1)
	{
		_1 = null;
		_1 = null;
		BattleActorBase currentCalcAttackTarget = m_currentCalcAttackTarget;
		m_currentCalcAttackTarget = _1;
		try
		{
			switch (_0024oPC())
			{
			case SkillDamageType.SkillDamageType_None:
			case SkillDamageType.SkillDamageType_Physic:
				_1 = _0024YCA(_1, _1, _1, _1, _1);
				break;
			case SkillDamageType.SkillDamageType_Magic:
				_1 = _0024zCA(_1, _1, _1, _1, _1);
				break;
			case SkillDamageType.SkillDamageType_Absolute:
				_1 = _0024ZCA(_1, _1, _1, _1, _1);
				break;
			case SkillDamageType.SkillDamageType_Heal:
				_1 = _0024cdA(_1);
				break;
			case SkillDamageType.SkillDamageType_ShieldHeal:
				_1 = _0024CdA(_1);
				break;
			case SkillDamageType.SkillDamageType_KillMe:
				_1 = _0024AdA(_1);
				break;
			case SkillDamageType.SkillDamageType_SpecialAbsolute:
				_1 = _0024adA(_1);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (_1 != null && DirectSrcBuf != null && DirectSrcBuf._0024Ul(FightLogicFlag.FightLogicFlag_DamageIgnoreShield))
			{
				_1.m_isIgnoreShield = true;
			}
			_0024ShA(_1);
			m_changeedDamageType = null;
			if (m_skillProxy != null)
			{
				m_skillProxy._0024IPC(_1, _1, _1, _1, _1, _1, _1);
			}
		}
		finally
		{
			m_currentCalcAttackTarget = currentCalcAttackTarget;
		}
	}

	public void _0024PhA(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, bool _1, out DamageInfo _1, out HealInfo _1)
	{
		_0024gpC(_1, _1, _1, _1, _1, out _1, out _1);
		_0024QhA(_1, _1, _1: true);
		if (_1 != null && _1.m_damage > 0 && _1 is BattleActorChar battleActorChar && battleActorChar._0024ZEC() && !battleActorChar._0024afC())
		{
			battleActorChar._0024nfC()._0024vMC(_1);
		}
	}

	public void _0024qhA(BattleActorBase _1, DamageInfo _1)
	{
		if (_1 == null || !_0024gCA())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024YBC(_0024NP))
		{
			if (item._0024CgC() && item is IActorBufModifyDamageValueBySkillCanBeATriggerSrc actorBufModifyDamageValueBySkillCanBeATriggerSrc)
			{
				_1.m_damage = actorBufModifyDamageValueBySkillCanBeATriggerSrc._0024nGC(_1.m_damage);
			}
		}
	}

	protected void _0024QhA(DamageInfo _1, bool _1, bool _1)
	{
		if (_1 != null && m_env != null)
		{
			m_env._0024JmC()._0024EYC(m_charOwner, this, _1, _1, _1);
		}
	}

	public void _0024rhA(BattleActorBase _1, DamageInfo _1)
	{
		if (_1 == null || !_0024gCA())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024WBC<ActorBufBase>(BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerSrcFinalDamagePercent))
		{
			if (item._0024CgC())
			{
				((ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)item)._0024GS(_1.m_damage);
			}
		}
	}

	protected void _0024RhA(BattleActorBase _1, HealInfo _1)
	{
		if (_1 != null && _0024gCA())
		{
			_1.m_overHeal = 0;
			if (_1.m_heal + _1.GetCurrHp() > _1._0024dBC())
			{
				_1.m_overHeal = _1.m_heal - (_1._0024dBC() - _1.GetCurrHp());
			}
		}
	}

	protected void _0024shA(BattleActorBase _1, HealInfo _1)
	{
		if (_1 == null || !_1._0024JyA() || !_0024gCA())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024yBC(_0024oP))
		{
			if (item._0024CgC() && item is IActorBufTriggerOnOverHeal actorBufTriggerOnOverHeal)
			{
				actorBufTriggerOnOverHeal._0024VHC(_1.m_overHeal);
			}
		}
	}

	private void _0024ShA(DamageInfo _1)
	{
		if (_1 != null && DirectSrcBuf != null && DirectSrcBuf._0024Ul(FightLogicFlag.FightLogicFlag_IsGuardAttack))
		{
			_1.m_isFromGuardAttack = true;
		}
	}

	public virtual SkillDamageType _0024oPC()
	{
		if (m_damageType.HasValue)
		{
			return m_damageType.Value;
		}
		using (IEnumerator<ActorBufAttackTypeExchange> enumerator = m_owner._0024WBC<ActorBufAttackTypeExchange>(BufFuncType.BufFuncType_AttackTypeExchange).GetEnumerator())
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

	protected Fix64 _0024thA()
	{
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataConfigableConst(1).Value);
	}

	protected Fix64 _0024ThA()
	{
		return new Fix64(ConfigDataLoader.Instance.GetConfigDataConfigableConst(2).Value);
	}

	public bool _0024uhA()
	{
		return m_skillPipeAttackFast;
	}
}
