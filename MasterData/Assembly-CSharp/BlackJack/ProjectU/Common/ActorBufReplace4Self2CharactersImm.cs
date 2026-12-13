using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplace4Self2CharactersImm : ActorBufReplace4Self2Characters
{
	public ActorBufReplace4Self2CharactersImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}
}
