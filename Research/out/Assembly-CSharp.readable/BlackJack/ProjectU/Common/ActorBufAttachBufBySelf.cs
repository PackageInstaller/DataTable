using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelf : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBufBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		if (!m_owner._0024FJC() && _0024Kk() == 0 && _0024lk() == 1)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024lk());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Kk(), _0024lk(), _0024Lk(), _0024PlC());
		}
	}

	private int _0024Kk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024lk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Lk()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual bool _0024PlC()
	{
		return false;
	}
}
