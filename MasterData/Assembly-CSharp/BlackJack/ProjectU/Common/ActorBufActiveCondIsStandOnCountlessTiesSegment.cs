using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsStandOnCountlessTiesSegment : ActorBufActiveCondBase
{
	public ActorBufActiveCondIsStandOnCountlessTiesSegment(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!p1._0024al()._0024dKC())
		{
			return false;
		}
		return p1._0024al()._0024cKC().Contains(p1._0024al()._0024oGC());
	}
}
