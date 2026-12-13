using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCastSkillBySelfOnSelfDead : ActorBufTriggerable
{
	public ActorBufCastSkillBySelfOnSelfDead(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		m_owner._0024ZeC(_0024tL(), this)._0024VoC(m_owner._0024WbC());
	}

	private int _0024tL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
