using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCastSkillBySelfOnSelfDead : ActorBufTriggerable
{
	public ActorBufCastSkillBySelfOnSelfDead(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		m_owner._0024RJC(_0024tL(), this)._0024sTC(m_owner._0024oGC());
	}

	private int _0024tL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
