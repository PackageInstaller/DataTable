using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDuplicateBufBySelf : ActorBufDuplicateBuf
{
	public ActorBufDuplicateBufBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = ((m_confInfo.FuncParams.Count <= 5) ? 1 : m_confInfo.FuncParams.get_Item(5));
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Yo(), _0024SlC(), _0024tlC());
	}

	protected int _0024Yo()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024SlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024tlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024TlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024ulC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
