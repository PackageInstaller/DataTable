using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActorShareHp : ActorBufBase
{
	public ActorBufActorShareHp(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		_0024El()._0024Wgd();
	}

	public void _0024FJ(DamageInfo p1, HealInfo p2)
	{
		_0024gJ(p1);
		_0024GJ(p2);
		_0024El()._0024mfd();
	}

	private void _0024gJ(DamageInfo p1)
	{
		if (p1 != null && p1.m_destActor != null && p1.m_destActor._0024wgC() == _0024hJ())
		{
			BattleActorBase battleActorBase = _0024El()._0024Ved(_0024HJ());
			if (battleActorBase != null)
			{
				ActorBufTriggerHelper._0024eU(battleActorBase, p1.m_srcActor, p1.AllDamage, p1.m_damgeType, p1.m_damageSign, p1.m_sourceInfo, p1.m_directSrcActor, p1.m_isIgnoreShield);
			}
		}
	}

	private void _0024GJ(HealInfo p1)
	{
		if (p1 != null && p1.m_destActor != null && p1.m_destActor._0024wgC() == _0024hJ() && _0024El()._0024Ved(_0024HJ()) is BattleActorChar p2)
		{
			ActorBufTriggerHelper._0024fU(p1.m_srcActor, p2, p1.m_heal, p1.m_isHealSelf, p1.m_flag, p1.m_isFromActiveSkill);
		}
	}

	private int _0024hJ()
	{
		int num = m_owner._0024wgC();
		if (m_confInfo.FuncParams.get_Item(0) == num)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024HJ()
	{
		return m_owner._0024wgC();
	}
}
