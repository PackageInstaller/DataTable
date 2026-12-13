using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf2Opponents : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBuf2Opponents(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024yJ(), _0024YJ());
	}

	protected int _0024yJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024YJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
