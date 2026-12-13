using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCastSkillBySelfOnSelfDead : ActorBufTriggerable
{
	public ActorBufCastSkillBySelfOnSelfDead(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		m_owner._0024VIC(_0024tL(), this)._0024SSC(m_owner._0024SFC());
	}

	private int _0024tL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
