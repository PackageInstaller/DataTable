using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondOwnerSign : ActorBufActiveCondBase
{
	private readonly ActorSign _0024ch;

	public ActorBufActiveCondOwnerSign(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024ch = (ActorSign)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		return p1._0024al()._0024XgC() == _0024ch;
	}
}
