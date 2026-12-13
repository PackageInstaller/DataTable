using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelf : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBufBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		if (!m_owner._0024oeC() && _0024Kk() == 0 && _0024lk() == 1)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024lk());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Kk(), _0024lk(), _0024Lk(), _0024VFC());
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

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual bool _0024VFC()
	{
		return false;
	}
}
