using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterImm : ActorBufTransformToCharacterBase
{
	public ActorBufTransformToCharacterImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		_0024du();
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}
}
