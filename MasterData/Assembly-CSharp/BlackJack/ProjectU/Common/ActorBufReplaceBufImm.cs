using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceBufImm : ActorBufReplaceBuf
{
	public ActorBufReplaceBufImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024wr(), _0024pr(), _0024Pr());
	}

	protected int _0024wr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}
}
