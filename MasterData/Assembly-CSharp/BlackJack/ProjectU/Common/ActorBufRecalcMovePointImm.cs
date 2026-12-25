using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRecalcMovePointImm : ActorBufTriggerable
{
	public ActorBufRecalcMovePointImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		m_owner._0024xJC(null, $"ActorBufRecalcMovePointImm id={_0024wK()}");
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}
}
