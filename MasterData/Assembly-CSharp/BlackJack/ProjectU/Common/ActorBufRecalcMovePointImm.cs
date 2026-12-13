using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRecalcMovePointImm : ActorBufTriggerable
{
	public ActorBufRecalcMovePointImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		m_owner._0024bjC(null, $"ActorBufRecalcMovePointImm id={_0024wK()}");
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}
}
