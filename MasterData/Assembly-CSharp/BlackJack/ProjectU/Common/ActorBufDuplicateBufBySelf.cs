using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDuplicateBufBySelf : ActorBufDuplicateBuf
{
	public ActorBufDuplicateBufBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = ((m_confInfo.FuncParams.Count <= 5) ? 1 : m_confInfo.FuncParams.get_Item(5));
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Yo(), _0024wGC(), _0024WGC());
	}

	protected int _0024Yo()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024wGC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024WGC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024xGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024XGC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
