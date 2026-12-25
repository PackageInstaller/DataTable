using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModify : ActorBufBase
{
	public ActorBufPropertiesModify(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!p1._0024eIC() && _0024vl(p1: true) && m_owner._0024ghC().ActionInitiator == m_owner)
		{
			p1._0024FIC();
		}
	}

	public override bool _0024mLC()
	{
		return true;
	}
}
