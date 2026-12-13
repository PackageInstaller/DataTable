using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage4SelfImm : ActorBufDamage4Self
{
	public ActorBufDamage4SelfImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}
}
