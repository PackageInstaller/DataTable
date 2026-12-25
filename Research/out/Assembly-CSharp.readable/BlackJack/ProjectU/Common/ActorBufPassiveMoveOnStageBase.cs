using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveOnStageBase : ActorBufPassiveMoveBase, IActorBufPassiveMoveActionProcess
{
	protected ActorBufPassiveMoveOnStageBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024bnC()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	protected override PassiveMoveType _0024RLC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024BnC()
	{
		if (m_confInfo.FuncParams.Count < 2)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int? _0024sLC()
	{
		return _0024fq(2);
	}

	protected override PositveMoveType _0024cnC()
	{
		if (m_confInfo.FuncParams.Count < 4)
		{
			return PositveMoveType.PositveMoveType_None;
		}
		return (PositveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024CnC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override bool _0024dnC()
	{
		if (m_confInfo.FuncParams.Count < 6)
		{
			return false;
		}
		return m_confInfo.FuncParams.get_Item(5) == 1;
	}

	protected override int? _0024DnC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return -1;
	}

	protected override bool _0024enC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	public int _0024AnC()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) > 0)
		{
			return m_triggerAnnounceProcessId;
		}
		return 0;
	}

	protected override int? _0024EnC()
	{
		return _0024fq(10);
	}
}
