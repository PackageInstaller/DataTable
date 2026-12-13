using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveOnStageBase : ActorBufPassiveMoveBase, IActorBufPassiveMoveActionProcess
{
	protected ActorBufPassiveMoveOnStageBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024DmC()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	protected override PassiveMoveType _0024uKC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024emC()
	{
		if (m_confInfo.FuncParams.Count < 2)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int? _0024UKC()
	{
		return _0024Eq(2);
	}

	protected override PositveMoveType _0024EmC()
	{
		if (m_confInfo.FuncParams.Count < 4)
		{
			return PositveMoveType.PositveMoveType_None;
		}
		return (PositveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024fmC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override bool _0024FmC()
	{
		if (m_confInfo.FuncParams.Count < 6)
		{
			return false;
		}
		return m_confInfo.FuncParams.get_Item(5) == 1;
	}

	protected override int? _0024gmC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return -1;
	}

	protected override bool _0024GmC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	public int _0024dmC()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) > 0)
		{
			return m_triggerAnnounceProcessId;
		}
		return 0;
	}

	protected override int? _0024hmC()
	{
		return _0024Eq(10);
	}
}
