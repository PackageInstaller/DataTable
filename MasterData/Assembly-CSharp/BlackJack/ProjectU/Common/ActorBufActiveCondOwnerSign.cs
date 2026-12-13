using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondOwnerSign : ActorBufActiveCondBase
{
	private readonly ActorSign _0024ch;

	public ActorBufActiveCondOwnerSign(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024ch = (ActorSign)_1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		return _1._0024al()._0024cFC() == _0024ch;
	}
}
