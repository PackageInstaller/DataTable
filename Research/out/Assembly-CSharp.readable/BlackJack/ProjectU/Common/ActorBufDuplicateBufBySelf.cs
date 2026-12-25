using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDuplicateBufBySelf : ActorBufDuplicateBuf
{
	public ActorBufDuplicateBufBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_bufFlow = ((m_confInfo.FuncParams.Count <= 5) ? 1 : m_confInfo.FuncParams.get_Item(5));
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Yo(), _0024qmC(), _0024QmC());
	}

	protected int _0024Yo()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024qmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024QmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024rmC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024RmC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
