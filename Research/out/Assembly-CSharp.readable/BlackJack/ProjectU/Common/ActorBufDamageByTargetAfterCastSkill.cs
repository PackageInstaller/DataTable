using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByTargetAfterCastSkill : ActorBufDamage2Targets
{
	public ActorBufDamageByTargetAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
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

	protected override void _0024FlC()
	{
		if (_0024wn())
		{
			List<BattleActorBase> p = _0024hlC();
			int p2 = _0024AmC();
			Grid2D p3 = m_owner._0024ghC().ActiveSkill._0024CEA()._0024DH();
			m_owner._0024NAb(m_owner, p3, p4: true, p2);
			_0024qM(p, p2: false);
		}
		else
		{
			base._0024FlC();
		}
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

	protected bool _0024wn()
	{
		if (m_confInfo.FuncParams.Count > 15)
		{
			return m_confInfo.FuncParams.get_Item(15) > 0;
		}
		return false;
	}

	protected override int _0024bmC()
	{
		if (m_confInfo.FuncParams.Count > 16)
		{
			return m_confInfo.FuncParams.get_Item(16);
		}
		return -1;
	}
}
