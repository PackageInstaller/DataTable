using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSelfGodDemonLinkSign : ActorBufActiveCondBase
{
	private readonly bool _0024eh;

	private readonly ActorSign _0024Eh;

	public ActorBufActiveCondSelfGodDemonLinkSign(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024eh = p1.CondParam1 == 1;
		_0024Eh = (ActorSign)p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		if (!battleActorChar._0024tjC(_0024eh, out var p2))
		{
			return false;
		}
		return _0024Eh == p2;
	}
}
