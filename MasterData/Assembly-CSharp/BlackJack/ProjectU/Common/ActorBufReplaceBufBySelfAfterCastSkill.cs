using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceBufBySelfAfterCastSkill : ActorBufReplaceBuf
{
	public ActorBufReplaceBufBySelfAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Vr(), _0024pr(), _0024Pr());
	}

	protected int _0024Vr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
