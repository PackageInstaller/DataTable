using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufBounceFlyingObjectHit : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	private BounceFlyingObjectHit _0024nH;

	protected DefaultSkillDamageFactorProvider m_skillDamageFactorProvider = new DefaultSkillDamageFactorProvider();

	public ActorBufBounceFlyingObjectHit(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(17));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(18));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(19));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(20));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(21));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(22));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(23));
	}

	public override List<BattleActorBase> _0024nFC()
	{
		if (m_bufEffectTargetsCollector != null)
		{
			return m_bufEffectTargetsCollector._0024YGC();
		}
		return EnumerableEmptyRefs.EmptyActorList;
	}

	protected override List<Grid2D> _0024NFC()
	{
		if (m_bufEffectTargetsCollector != null)
		{
			return m_bufEffectTargetsCollector._0024dgC();
		}
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	protected override void _0024oFC()
	{
		if (m_bufEffectTargetsCollector != null)
		{
			m_bufEffectTargetsCollector._0024vFC();
			m_bufEffectTargetsCollector._0024yGC();
		}
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024ZeC(8053, this);
		actorSkillBase._0024idA(_0024FL());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024IdA(_0024gL());
		actorSkillBase._0024jdA((int)(long)(new Fix64(_0024GL()) * fix * _0024jL()));
		actorSkillBase._0024ldA(_0024hL());
		actorSkillBase._0024LdA(_0024HL());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024KdA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024JL((SkillDamageFactorType)i)) * fix * _0024jL()));
		}
		ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase = actorSkillBase as ActorSkillNonNormalAttackBase;
		_0024nH = new BounceFlyingObjectHit(_0024tgC(), m_owner, _0024iL(), _0024kL(), _0024TgC(), _0024ugC(), IsBreakWhenOwnerIsDead, _0024UgC());
		_0024nH._0024gGA(actorSkillNonNormalAttackBase, _0024nFC(), _1: false, _1: false, _0024EL());
		_0024nH._0024wpC(_0024IL());
		_0024nH._0024WpC(_1: true);
		actorSkillNonNormalAttackBase._0024xdA(_0024nH);
		actorSkillBase._0024VoC(null, _0024nFC());
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024lFC()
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

	protected virtual List<int> _0024tgC()
	{
		return m_confInfo.FuncParams;
	}

	protected virtual bool _0024TgC()
	{
		return false;
	}

	protected virtual bool _0024ugC()
	{
		return true;
	}

	protected virtual bool _0024UgC()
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

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(15) == 1;
	}

	public override bool _0024cgC()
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

	public int _0024JL(SkillDamageFactorType _1)
	{
		return m_skillDamageFactorProvider._0024EGC(_1);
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
