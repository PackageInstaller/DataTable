using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseBufBySelf : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseBufBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024go(), _0024Go(), _0024ho(), _0024Ho());
	}

	private int _0024go()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Go()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ho()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024oGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024OGC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override bool _0024pGC()
	{
		if (m_confInfo.FuncParams.Count >= 6)
		{
			return m_confInfo.FuncParams.get_Item(5) == 1;
		}
		return false;
	}

	protected bool _0024Ho()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) == 1;
		}
		return false;
	}

	protected override bool _0024PGC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}
}
