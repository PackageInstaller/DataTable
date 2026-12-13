using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufExtraActiveSelf : ActorBufTriggerable
{
	protected ActorBufExtraActiveSelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (_0024El()._0024SYC().ActionInitiator != m_owner)
		{
			return false;
		}
		if (m_owner._0024xEC())
		{
			return false;
		}
		return true;
	}

	protected override void _0024LFC()
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
		{
			_0024El()._0024iab(m_owner, ProcessImmuneType.ExtraActive);
			return;
		}
		m_owner._0024qI(_1: false, m_owner);
		m_owner._0024XZA(m_owner, m_owner, 0, 0);
	}
}
