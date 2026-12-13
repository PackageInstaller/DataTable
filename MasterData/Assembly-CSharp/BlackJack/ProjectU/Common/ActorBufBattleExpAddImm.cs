using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufBattleExpAddImm : ActorBufTriggerable
{
	public ActorBufBattleExpAddImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		int num = _0024BL();
		_0024El()._0024aDd(num);
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	private int _0024BL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
