using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByTargetLocationAfterOtherCastSkill : ActorBufDamage2Targets
{
	protected BattleActorChar m_triggerTarget;

	public ActorBufDamageByTargetLocationAfterOtherCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(7));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(12));
	}

	protected override void _0024flC()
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

	protected override bool _0024ZLC()
	{
		if (m_confInfo.FuncParams.Count > 18)
		{
			return m_confInfo.FuncParams.get_Item(18) > 0;
		}
		return false;
	}

	protected override void _0024FlC()
	{
		List<BattleActorBase> list = _0024hlC();
		if (!_0024ZLC() || list == null || list.Count <= 1)
		{
			_0024qM(list);
			return;
		}
		int p = _0024AmC();
		Grid2D p2 = _0024yn();
		m_owner._0024NAb(m_owner, p2, p4: true, p);
		_0024qM(list, p2: false);
	}

	protected override void _0024XLC(ActorSkillBase p1, IEnumerable<BattleActorBase> p2)
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		ActorSkillBase activeSkill = fightCtx.ActiveSkill;
		if (activeSkill != null)
		{
			CooperateAttackStage cooperateAttackStage = fightCtx.CooperateAttackStage;
			fightCtx.CooperateAttackStage = CooperateAttackStage.DamageByTargetLocation;
			activeSkill._0024UeA(p1);
			base._0024XLC(p1, p2);
			fightCtx.CooperateAttackStage = cooperateAttackStage;
			activeSkill._0024UeA(null);
		}
		else
		{
			base._0024XLC(p1, p2);
		}
	}

	protected Grid2D _0024yn()
	{
		return (m_bufEffectTargetsCollector as ActorBufEffectTargetsCollectorByTargetActor)._0024gO();
	}

	protected override SkillDamageType _0024vLC()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(3);
	}

	protected override ActorSign _0024VLC()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(4);
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(5) == 1;
	}

	protected override int _0024wLC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024WLC()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}

	protected override int _0024xLC()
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
		if (!(m_owner._0024ihC(num) is IActorBufChangeableRange actorBufChangeableRange))
		{
			return result;
		}
		int num2 = actorBufChangeableRange._0024SNC();
		if (num2 < 0)
		{
			return result;
		}
		return num2;
	}

	protected virtual SkillFormType? _0024BmC()
	{
		int p = _0024BN();
		return ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p)?.FormType;
	}

	protected virtual BattleGrid _0024cmC()
	{
		return m_owner._0024oGC();
	}

	public bool _0024cN(BattleActorBase p1, bool p2 = true)
	{
		if (!(p1 is BattleActorChar battleActorChar) || battleActorChar._0024iGC() || battleActorChar._0024kkC())
		{
			return false;
		}
		if (!ActorBufTargetFilter._0024vx(_0024al(), p1, _0024zn(), this))
		{
			return false;
		}
		if (p2)
		{
			SkillFormType? skillFormType = _0024BmC();
			if (!skillFormType.HasValue)
			{
				return false;
			}
			if (skillFormType.Value != SkillFormType.SkillFormType_All && !_0024CmC(p1, skillFormType.Value))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual bool _0024CmC(BattleActorBase p1, SkillFormType p2)
	{
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024LtC()._0024BvC(_0024cmC(), p2, null);
		bool result = false;
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null && p1._0024CI(item))
			{
				result = true;
				break;
			}
		}
		listUsePool._0024if();
		return result;
	}

	public bool _0024CN(BattleActorBase p1, BattleActorBase p2, BattleActorBase p3)
	{
		_0024emC(p1, p2);
		if (!_0024QlC())
		{
			return false;
		}
		_0024FmC(p1, p3, _0024hlC().Count);
		return true;
	}

	protected virtual bool _0024dmC()
	{
		return true;
	}

	public virtual bool _0024DmC()
	{
		return false;
	}

	protected void _0024dN(BattleActorBase p1)
	{
		int num = _0024bN();
		if (num > 0)
		{
			p1?._0024AHC(num, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this, p9: false, null, p11: true, p12: false);
		}
	}

	protected virtual void _0024FmC(BattleActorBase p1, BattleActorBase p2, int p3)
	{
		if (p3 > 0)
		{
			int num = _0024aN();
			if (num > 0)
			{
				p2?._0024AHC(num, p3, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
			num = _0024AN();
			if (num > 0)
			{
				m_owner._0024AHC(num, p3, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
		}
		if (_0024dmC())
		{
			_0024dN(p1);
		}
	}

	protected virtual void _0024emC(BattleActorBase p1, BattleActorBase p2)
	{
		if (m_bufEffectTargetsCollector == null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTargetActor(this, p1, p2, _0024Wn(), _0024xn(), _0024Xn());
		}
		else
		{
			((ActorBufEffectTargetsCollectorByTargetActor)m_bufEffectTargetsCollector)._0024FO(p1, p2);
		}
		m_triggerTarget = p1 as BattleActorChar;
	}
}
