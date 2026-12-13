using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufByTarget : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBufByTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024sk(), _0024Sk(), _0024tk(), _0024Tk());
	}

	protected int _0024sk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024Sk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024tk()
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

	private bool _0024Tk()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}
}
