using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceBufBySelfAfterCastSkill : ActorBufReplaceBuf
{
	public ActorBufReplaceBufBySelfAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Wr(), _0024qr(), _0024Qr());
	}

	protected int _0024Wr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
