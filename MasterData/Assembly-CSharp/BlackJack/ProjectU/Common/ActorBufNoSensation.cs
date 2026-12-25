using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufNoSensation : ActorBufBase, IActorBufNoSensation
{
	public ActorBufNoSensation(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024WMC(ActorBufBase p1)
	{
		return true;
	}
}
