using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByTargetAfterCastSkill : ActorBufDamage2Targets
{
	public ActorBufDamageByTargetAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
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
		if (_0024wn())
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySkillTarget(this, _0024vn(), _0024Vn());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024Un(), _0024vn(), _0024Vn());
		}
	}

	private int _0024Un()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024vn()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Vn()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override void _0024LFC()
	{
		if (_0024wn())
		{
			List<BattleActorBase> list = _0024nFC();
			int num = _0024GGC();
			Grid2D grid2D = m_owner._0024OBC().ActiveSkill._0024aEA()._0024dH();
			m_owner._0024Hab(m_owner, grid2D, _1: true, num);
			_0024qM(list, _1: false);
		}
		else
		{
			base._0024LFC();
		}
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

	protected bool _0024wn()
	{
		if (m_confInfo.FuncParams.Count > 15)
		{
			return m_confInfo.FuncParams.get_Item(15) > 0;
		}
		return false;
	}

	protected override int _0024hGC()
	{
		if (m_confInfo.FuncParams.Count > 16)
		{
			return m_confInfo.FuncParams.get_Item(16);
		}
		return -1;
	}
}
