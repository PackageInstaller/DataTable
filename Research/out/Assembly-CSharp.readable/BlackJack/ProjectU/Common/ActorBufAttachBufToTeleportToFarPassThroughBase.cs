using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufToTeleportToFarPassThroughBase : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBufToTeleportToFarPassThroughBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(this, 0, _0024Xk(), 0, _0024yk());
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024LlC()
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
