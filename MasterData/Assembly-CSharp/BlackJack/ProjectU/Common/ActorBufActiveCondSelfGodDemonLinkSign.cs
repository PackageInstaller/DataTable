using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSelfGodDemonLinkSign : ActorBufActiveCondBase
{
	private readonly bool _0024eh;

	private readonly ActorSign _0024Eh;

	public ActorBufActiveCondSelfGodDemonLinkSign(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024eh = _1.CondParam1 == 1;
		_0024Eh = (ActorSign)_1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		if (!battleActorChar._0024BeC(_0024eh, out var _2))
		{
			return false;
		}
		return _0024Eh == _2;
	}
}
