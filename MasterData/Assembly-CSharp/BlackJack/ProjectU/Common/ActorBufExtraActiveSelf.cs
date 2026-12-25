using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufExtraActiveSelf : ActorBufTriggerable
{
	protected ActorBufExtraActiveSelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (_0024El()._0024Wed().ActionInitiator != m_owner)
		{
			return false;
		}
		if (m_owner._0024rkC())
		{
			return false;
		}
		return true;
	}

	protected override void _0024FlC()
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
		{
			_0024El()._0024oAb(m_owner, ProcessImmuneType.ExtraActive);
			return;
		}
		m_owner._0024qI(p1: false, m_owner);
		m_owner._0024DAb(m_owner, m_owner, 0, 0);
	}
}
