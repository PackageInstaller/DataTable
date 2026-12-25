using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttackAndBounceFlyingObjectHit : ActorBufTriggerable
{
	private IActorBufEffectTargetsCollector _0024gH;

	private AttackAndBounceFlyingObjectHit _0024GH;

	private readonly DefaultSkillDamageFactorProvider _0024hH = new DefaultSkillDamageFactorProvider();

	public ActorBufAttackAndBounceFlyingObjectHit(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(17));
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(18));
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(19));
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(20));
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(21));
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(22));
		_0024hH._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(23));
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return _0024gH._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return _0024gH._0024xlC();
	}

	protected override void _0024ilC()
	{
		_0024gH._0024plC();
		_0024gH._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8053, this);
		actorSkillBase._0024KdA(_0024dK());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024ldA(_0024DK());
		actorSkillBase._0024LdA((int)(long)(new Fix64(_0024eK()) * fix * _0024GK()));
		actorSkillBase._0024NdA(_0024EK());
		actorSkillBase._0024odA(_0024fK());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024ndA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024hK((SkillDamageFactorType)i)) * fix * _0024GK()));
		}
		ActorSkillNonNormalAttackBase actorSkillNonNormalAttackBase = actorSkillBase as ActorSkillNonNormalAttackBase;
		_0024GH = new AttackAndBounceFlyingObjectHit(m_confInfo.FuncParams, m_owner);
		_0024GH._0024mGA(actorSkillNonNormalAttackBase, _0024hlC(), _0024gK());
		_0024GH._0024tUC(_0024FK());
		_0024GH._0024TUC(p1: true);
		actorSkillNonNormalAttackBase._0024ZdA(_0024GH);
		actorSkillBase._0024sTC(null, _0024hlC());
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024flC()
	{
		_0024gH = new ActorBufEffectTargetsCollectorBySelf(this, _0024BK(), _0024cK(), _0024CK());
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

	private int _0024hK(SkillDamageFactorType p1)
	{
		return _0024hH._0024YLC(p1);
	}
}
