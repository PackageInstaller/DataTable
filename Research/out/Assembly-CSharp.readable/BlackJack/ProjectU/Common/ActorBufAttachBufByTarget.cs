using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufByTarget : ActorBufAttachBuf2Targets
{
	protected ActorBufAttachBufByTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LlC()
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
