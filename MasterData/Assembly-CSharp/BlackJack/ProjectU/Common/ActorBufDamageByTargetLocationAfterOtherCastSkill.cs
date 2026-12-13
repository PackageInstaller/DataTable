using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByTargetLocationAfterOtherCastSkill : ActorBufDamage2Targets
{
	protected BattleActorChar m_triggerTarget;

	public ActorBufDamageByTargetLocationAfterOtherCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(7));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(12));
	}

	protected override void _0024lFC()
	{
	}

	protected int _0024Wn()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024xn()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Xn()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override bool _0024FGC()
	{
		if (m_confInfo.FuncParams.Count > 18)
		{
			return m_confInfo.FuncParams.get_Item(18) > 0;
		}
		return false;
	}

	protected override void _0024LFC()
	{
		List<BattleActorBase> list = _0024nFC();
		if (!_0024FGC() || list == null || list.Count <= 1)
		{
			_0024qM(list);
			return;
		}
		int num = _0024GGC();
		Grid2D grid2D = _0024yn();
		m_owner._0024Hab(m_owner, grid2D, _1: true, num);
		_0024qM(list, _1: false);
	}

	protected override void _0024DGC(ActorSkillBase _1, IEnumerable<BattleActorBase> _1)
	{
		FightCtx fightCtx = _0024El()._0024SYC();
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		if (activeSkill != null)
		{
			CooperateAttackStage cooperateAttackStage = fightCtx.CooperateAttackStage;
			fightCtx.CooperateAttackStage = CooperateAttackStage.DamageByTargetLocation;
			activeSkill._0024seA(_1);
			base._0024DGC(_1, _1);
			fightCtx.CooperateAttackStage = cooperateAttackStage;
			activeSkill._0024seA(null);
		}
		else
		{
			base._0024DGC(_1, _1);
		}
	}

	protected Grid2D _0024yn()
	{
		return (m_bufEffectTargetsCollector as ActorBufEffectTargetsCollectorByTargetActor)._0024gO();
	}

	protected override SkillDamageType _0024bGC()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(3);
	}

	protected override ActorSign _0024BGC()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(4);
	}

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(5) == 1;
	}

	protected override int _0024cGC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024CGC()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}

	protected override int _0024dGC()
	{
		return m_confInfo.FuncParams.get_Item(14);
	}

	protected int _0024Yn()
	{
		return m_confInfo.FuncParams.get_Item(15);
	}

	protected int _0024zn()
	{
		return m_confInfo.FuncParams.get_Item(16);
	}

	protected int _0024Zn()
	{
		if (m_confInfo.FuncParams.Count > 17)
		{
			return m_confInfo.FuncParams.get_Item(17);
		}
		return -1;
	}

	protected int _0024aN()
	{
		if (m_confInfo.FuncParams.Count > 19)
		{
			return m_confInfo.FuncParams.get_Item(19);
		}
		return -1;
	}

	protected int _0024AN()
	{
		if (m_confInfo.FuncParams.Count > 20)
		{
			return m_confInfo.FuncParams.get_Item(20);
		}
		return -1;
	}

	protected int _0024bN()
	{
		if (m_confInfo.FuncParams.Count > 21)
		{
			return m_confInfo.FuncParams.get_Item(21);
		}
		return -1;
	}

	protected int _0024BN()
	{
		int result = _0024Yn();
		int num = _0024Zn();
		if (num < 0)
		{
			return result;
		}
		if (!(m_owner._0024QBC(num) is IActorBufChangeableRange actorBufChangeableRange))
		{
			return result;
		}
		int num2 = actorBufChangeableRange._0024XiC();
		if (num2 < 0)
		{
			return result;
		}
		return num2;
	}

	protected virtual SkillFormType? _0024HGC()
	{
		int num = _0024BN();
		return ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num)?.FormType;
	}

	protected virtual BattleGrid _0024iGC()
	{
		return m_owner._0024WbC();
	}

	public bool _0024cN(BattleActorBase _1, bool _1 = true)
	{
		if (!(_1 is BattleActorChar battleActorChar) || battleActorChar._0024QbC() || battleActorChar._0024sEC())
		{
			return false;
		}
		if (!ActorBufTargetFilter._0024VT(_0024al(), _1, _0024zn(), this))
		{
			return false;
		}
		if (_1)
		{
			SkillFormType? skillFormType = _0024HGC();
			if (!skillFormType.HasValue)
			{
				return false;
			}
			if (skillFormType.Value != SkillFormType.SkillFormType_All && !_0024IGC(_1, skillFormType.Value))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual bool _0024IGC(BattleActorBase _1, SkillFormType _1)
	{
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024qNC()._0024EPC(_0024iGC(), _1, null);
		bool result = false;
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null && _1._0024CI(item))
			{
				result = true;
				break;
			}
		}
		listUsePool._0024Hf();
		return result;
	}

	public bool _0024CN(BattleActorBase _1, BattleActorBase _1, BattleActorBase _1)
	{
		_0024kGC(_1, _1);
		if (!_0024WFC())
		{
			return false;
		}
		_0024LGC(_1, _1, _0024nFC().Count);
		return true;
	}

	protected virtual bool _0024jGC()
	{
		return true;
	}

	public virtual bool _0024JGC()
	{
		return false;
	}

	protected void _0024dN(BattleActorBase _1)
	{
		int num = _0024bN();
		if (num > 0)
		{
			_1?._0024jcC(num, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this, false, null, true, false);
		}
	}

	protected virtual void _0024LGC(BattleActorBase _1, BattleActorBase _1, int _1)
	{
		if (_1 > 0)
		{
			int num = _0024aN();
			if (num > 0)
			{
				_1?._0024jcC(num, _1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
			num = _0024AN();
			if (num > 0)
			{
				m_owner._0024jcC(num, _1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
		}
		if (_0024jGC())
		{
			_0024dN(_1);
		}
	}

	protected virtual void _0024kGC(BattleActorBase _1, BattleActorBase _1)
	{
		if (m_bufEffectTargetsCollector == null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTargetActor(this, _1, _1, _0024Wn(), _0024xn(), _0024Xn());
		}
		else
		{
			((ActorBufEffectTargetsCollectorByTargetActor)m_bufEffectTargetsCollector)._0024FO(_1, _1);
		}
		m_triggerTarget = _1 as BattleActorChar;
	}
}
