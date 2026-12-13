using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageBySpecialActor : ActorBufDamage2Targets
{
	protected ActorBufDamageBySpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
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
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie(this, _0024tn(), _0024Rn(), _0024sn(), _0024Sn());
	}

	protected override void _0024LFC()
	{
		m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;
		if (_0024un() == 1)
		{
			if (m_bufEffectTargetsCollector is ActorBufEffectTargetsCollectorBySpecialActor actorBufEffectTargetsCollectorBySpecialActor && actorBufEffectTargetsCollectorBySpecialActor._0024eO().Count > 0)
			{
				BattleGrid battleGrid = actorBufEffectTargetsCollectorBySpecialActor._0024eO().First();
				m_centerEfxGridForSeveralAoeSkill = battleGrid._0024dH();
			}
		}
		else if (_0024un() == 0)
		{
			m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;
		}
		base._0024LFC();
	}

	protected override void _0024eGC(IEnumerable<BattleActorBase> _1)
	{
		int num = _0024GGC();
		if (num > 0 && m_bufEffectTargetsCollector is ActorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie actorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie)
		{
			Grid2D grid2D = actorBufEffectTargetsCollectorBySpecialActorIncludeFacilitie._0024eO().First()._0024dH();
			m_owner._0024Hab(m_owner, grid2D, _1: true, num);
		}
	}

	protected override bool _0024fGC()
	{
		return _0024Tn();
	}

	private int _0024Rn()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024sn()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Sn()
	{
		return m_confInfo.FuncParams.get_Item(2);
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

	protected override int _0024GGC()
	{
		if (m_confInfo.FuncParams.Count > 17)
		{
			return m_confInfo.FuncParams.get_Item(17);
		}
		return 0;
	}

	protected int _0024tn()
	{
		return m_confInfo.FuncParams.get_Item(15);
	}

	protected bool _0024Tn()
	{
		if (m_confInfo.FuncParams.Count >= 17)
		{
			return m_confInfo.FuncParams.get_Item(16) != 0;
		}
		return false;
	}

	protected int _0024un()
	{
		return 1;
	}
}
