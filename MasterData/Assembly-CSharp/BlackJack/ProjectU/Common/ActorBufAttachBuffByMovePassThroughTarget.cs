using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuffByMovePassThroughTarget : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBuffByMovePassThroughTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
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

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
