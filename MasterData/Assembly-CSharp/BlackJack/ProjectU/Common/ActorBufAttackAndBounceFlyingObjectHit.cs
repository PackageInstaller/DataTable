using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttackAndBounceFlyingObjectHit : ActorBufTriggerable
{
	private IActorBufEffectTargetsCollector _0024FH;

	private AttackAndBounceFlyingObjectHit _0024gH;

	private readonly DefaultSkillDamageFactorProvider _0024GH = new DefaultSkillDamageFactorProvider();

	public ActorBufAttackAndBounceFlyingObjectHit(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(17));
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(18));
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(19));
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(20));
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(21));
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(22));
		_0024GH._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(23));
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return _0024FH._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return _0024FH._0024ZkC();
	}

	protected override void _0024KkC()
	{
		_0024FH._0024RkC();
		_0024FH._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024VIC(8053, this);
		actorSkillBase._0024FdA(_0024dK());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024gdA(_0024DK());
		actorSkillBase._0024GdA((int)(long)(new Fix64(_0024eK()) * fix * _0024GK()));
		actorSkillBase._0024IdA(_0024EK());
		actorSkillBase._0024jdA(_0024fK());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024idA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024hK((SkillDamageFactorType)i)) * fix * _0024GK()));
		}
		ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase = actorSkillBase as ActorSkillNonNormalAttackBase;
		_0024gH = new AttackAndBounceFlyingObjectHit(m_confInfo.FuncParams, m_owner);
		_0024gH._0024XgA(actorSkillNonNormalAttackBase, _0024JkC(), _0024gK());
		_0024gH._0024STC(_0024FK());
		_0024gH._0024tTC(_1: true);
		actorSkillNonNormalAttackBase._0024UdA(_0024gH);
		actorSkillBase._0024SSC(null, _0024JkC());
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	protected override void _0024HkC()
	{
		_0024FH = new ActorBufEffectTargetsCollectorBySelf(this, _0024BK(), _0024cK(), _0024CK());
	}

	private int _0024BK()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	private int _0024cK()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	private int _0024CK()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}

	private SkillDamageType _0024dK()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(13);
	}

	private ActorSign _0024DK()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(14);
	}

	public override bool _0024ykC()
	{
		return m_confInfo.FuncParams.get_Item(15) == 1;
	}

	public override bool _0024YkC()
	{
		if (m_confInfo.FuncParams.Count > 26)
		{
			return m_confInfo.FuncParams.get_Item(26) == 1;
		}
		return false;
	}

	private int _0024eK()
	{
		return m_confInfo.FuncParams.get_Item(16);
	}

	private int _0024EK()
	{
		if (m_confInfo.FuncParams.Count > 24)
		{
			return m_confInfo.FuncParams.get_Item(24);
		}
		return 0;
	}

	private int _0024fK()
	{
		if (m_confInfo.FuncParams.Count > 25)
		{
			return m_confInfo.FuncParams.get_Item(25);
		}
		return 0;
	}

	private int _0024FK()
	{
		if (m_confInfo.FuncParams.Count > 27)
		{
			return m_confInfo.FuncParams.get_Item(27);
		}
		return 0;
	}

	private bool _0024gK()
	{
		if (m_confInfo.FuncParams.Count > 28)
		{
			return m_confInfo.FuncParams.get_Item(28) > 0;
		}
		return false;
	}

	private Fix64 _0024GK()
	{
		return Fix64.One;
	}

	private int _0024hK(SkillDamageFactorType _1)
	{
		return _0024GH._0024blC(_1);
	}
}
