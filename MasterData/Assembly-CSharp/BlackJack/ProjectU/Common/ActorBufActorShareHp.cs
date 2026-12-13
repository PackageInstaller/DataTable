using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActorShareHp : ActorBufBase
{
	public ActorBufActorShareHp(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		_0024El()._0024SAd();
	}

	public void _0024FJ(DamageInfo _1, HealInfo _1)
	{
		_0024gJ(_1);
		_0024GJ(_1);
		_0024El()._0024iZC();
	}

	private void _0024gJ(DamageInfo _1)
	{
		if (_1 != null && _1.m_destActor != null && _1.m_destActor._0024EbC() == _0024hJ())
		{
			BattleActorBase battleActorBase = _0024El()._0024RYC(_0024HJ());
			if (battleActorBase != null)
			{
				ActorBufTriggerHelper._0024dU(battleActorBase, _1.m_srcActor, _1.AllDamage, _1.m_damgeType, _1.m_damageSign, _1.m_sourceInfo, _1.m_directSrcActor, _1.m_isIgnoreShield);
			}
		}
	}

	private void _0024GJ(HealInfo _1)
	{
		if (_1 != null && _1.m_destActor != null && _1.m_destActor._0024EbC() == _0024hJ() && _0024El()._0024RYC(_0024HJ()) is BattleActorChar battleActorChar)
		{
			ActorBufTriggerHelper._0024eU(_1.m_srcActor, battleActorChar, _1.m_heal, _1.m_isHealSelf, _1.m_flag, _1.m_isFromActiveSkill);
		}
	}

	private int _0024hJ()
	{
		int num = m_owner._0024EbC();
		if (m_confInfo.FuncParams.get_Item(0) == num)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024HJ()
	{
		return m_owner._0024EbC();
	}
}
