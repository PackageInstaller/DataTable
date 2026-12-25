using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseBuf2Opponents : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseBuf2Opponents(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	protected override int _0024imC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024ImC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
