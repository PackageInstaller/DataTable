using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufToTeleportToFarPassThroughBase : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBufToTeleportToFarPassThroughBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(this, 0, _0024Xk(), 0, _0024yk());
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Xk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024yk()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3);
		}
		return 0;
	}
}
