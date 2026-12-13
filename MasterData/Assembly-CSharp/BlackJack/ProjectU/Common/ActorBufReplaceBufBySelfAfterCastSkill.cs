using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceBufBySelfAfterCastSkill : ActorBufReplaceBuf
{
	public ActorBufReplaceBufBySelfAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024wr(), _0024Pr(), _0024qr());
	}

	protected int _0024wr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
