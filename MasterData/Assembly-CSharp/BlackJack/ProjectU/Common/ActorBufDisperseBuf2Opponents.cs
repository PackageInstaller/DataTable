using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseBuf2Opponents : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseBuf2Opponents(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024co(), _0024Co());
	}

	protected int _0024co()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Co()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024oGC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024OGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
