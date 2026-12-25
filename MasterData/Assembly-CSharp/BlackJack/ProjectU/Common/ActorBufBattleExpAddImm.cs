using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBattleExpAddImm : ActorBufTriggerable
{
	public ActorBufBattleExpAddImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		int p = _0024BL();
		_0024El()._0024cEd(p);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	private int _0024BL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
