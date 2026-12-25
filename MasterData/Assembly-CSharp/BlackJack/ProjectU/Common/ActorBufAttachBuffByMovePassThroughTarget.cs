using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuffByMovePassThroughTarget : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBuffByMovePassThroughTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByMovePassThrough(this, 0, _0024Yk(), _0024zk());
	}

	protected int _0024Yk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024zk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
