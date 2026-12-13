using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufExtraActiveSelf : ActorBufTriggerable
{
	protected ActorBufExtraActiveSelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (_0024El()._0024Udd().ActionInitiator != m_owner)
		{
			return false;
		}
		if (m_owner._0024tjC())
		{
			return false;
		}
		return true;
	}

	protected override void _0024ikC()
	{
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
		{
			_0024El()._0024Jab(m_owner, ProcessImmuneType.ExtraActive);
			return;
		}
		m_owner._0024qI(_1: false, m_owner);
		m_owner._0024zZA(m_owner, m_owner, 0, 0);
	}
}
