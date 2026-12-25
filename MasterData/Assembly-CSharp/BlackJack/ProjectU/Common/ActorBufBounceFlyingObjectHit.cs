using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufBounceFlyingObjectHit : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	private BounceFlyingObjectHit _0024NH;

	protected DefaultSkillDamageFactorProvider m_skillDamageFactorProvider = new DefaultSkillDamageFactorProvider();

	public ActorBufBounceFlyingObjectHit(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(17));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(18));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(19));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(20));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(21));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(22));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(23));
	}

	public override List<BattleActorBase> _0024hlC()
	{
		if (m_bufEffectTargetsCollector != null)
		{
			return m_bufEffectTargetsCollector._0024SmC();
		}
		return EnumerableEmptyRefs.EmptyActorList;
	}

	protected override List<Grid2D> _0024HlC()
	{
		if (m_bufEffectTargetsCollector != null)
		{
			return m_bufEffectTargetsCollector._0024xlC();
		}
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	protected override void _0024ilC()
	{
		if (m_bufEffectTargetsCollector != null)
		{
			m_bufEffectTargetsCollector._0024plC();
			m_bufEffectTargetsCollector._0024smC();
		}
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8053, this);
		actorSkillBase._0024KdA(_0024FL());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024ldA(_0024gL());
		actorSkillBase._0024LdA((int)(long)(new Fix64(_0024GL()) * fix * _0024jL()));
		actorSkillBase._0024NdA(_0024hL());
		actorSkillBase._0024odA(_0024HL());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024ndA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024JL((SkillDamageFactorType)i)) * fix * _0024jL()));
		}
		ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase = actorSkillBase as ActorSkillNonNormalAttackBase;
		_0024NH = new BounceFlyingObjectHit(_0024nLC(), m_owner, _0024iL(), _0024kL(), _0024NLC(), _0024oLC(), IsBreakWhenOwnerIsDead, _0024OLC());
		_0024NH._0024RGA(actorSkillNonNormalAttackBase, _0024hlC(), p3: false, p4: false, _0024EL());
		_0024NH._0024tUC(_0024IL());
		_0024NH._0024TUC(p1: true);
		actorSkillNonNormalAttackBase._0024ZdA(_0024NH);
		actorSkillBase._0024sTC(null, _0024hlC());
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024EL(), _0024fL(), 1);
	}

	protected int _0024EL()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	protected int _0024fL()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}

	protected virtual List<int> _0024nLC()
	{
		return m_confInfo.FuncParams;
	}

	protected virtual bool _0024NLC()
	{
		return false;
	}

	protected virtual bool _0024oLC()
	{
		return true;
	}

	protected virtual bool _0024OLC()
	{
		if (m_confInfo.FuncParams.Count > 30)
		{
			return m_confInfo.FuncParams.get_Item(30) > 0;
		}
		return false;
	}

	protected SkillDamageType _0024FL()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(13);
	}

	protected ActorSign _0024gL()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(14);
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(15) == 1;
	}

	public override bool _0024wlC()
	{
		if (m_confInfo.FuncParams.Count > 26)
		{
			return m_confInfo.FuncParams.get_Item(26) == 1;
		}
		return false;
	}

	protected int _0024GL()
	{
		return m_confInfo.FuncParams.get_Item(16);
	}

	protected int _0024hL()
	{
		if (m_confInfo.FuncParams.Count > 24)
		{
			return m_confInfo.FuncParams.get_Item(24);
		}
		return 0;
	}

	protected int _0024HL()
	{
		if (m_confInfo.FuncParams.Count > 25)
		{
			return m_confInfo.FuncParams.get_Item(25);
		}
		return 0;
	}

	protected SkillCastTargetFilterType _0024iL()
	{
		if (m_confInfo.FuncParams.Count > 27)
		{
			return (SkillCastTargetFilterType)m_confInfo.FuncParams.get_Item(27);
		}
		return SkillCastTargetFilterType.SkillCastTargetFilterType_All;
	}

	protected int _0024IL()
	{
		if (m_confInfo.FuncParams.Count > 28)
		{
			return m_confInfo.FuncParams.get_Item(28);
		}
		return 0;
	}

	protected Fix64 _0024jL()
	{
		return Fix64.One;
	}

	public int _0024JL(SkillDamageFactorType p1)
	{
		return m_skillDamageFactorProvider._0024YLC(p1);
	}

	protected BattleActorChar _0024kL()
	{
		if (m_confInfo.FuncParams.Count > 29 && m_confInfo.FuncParams.get_Item(29) > 0)
		{
			return _0024bl();
		}
		return m_owner;
	}
}
