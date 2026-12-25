using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDestinationEventResultInfo : TearlessGateEventResultInfo
{
	[CompilerGenerated]
	private int _0024luA;

	[CompilerGenerated]
	private TearlessGateLevelInfo _0024LuA;

	[CompilerGenerated]
	private TearlessGateResidentShopInfo _0024muA;

	public int NextLevelGroupConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024luA;
		}
		[CompilerGenerated]
		set
		{
			_0024luA = value;
		}
	}

	public TearlessGateLevelInfo NextLevelInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LuA;
		}
		[CompilerGenerated]
		set
		{
			_0024LuA = value;
		}
	}

	public TearlessGateResidentShopInfo ResidentShopInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024muA;
		}
		[CompilerGenerated]
		set
		{
			_0024muA = value;
		}
	}

	public TearlessGateDestinationEventResultInfo(Grid2D p1, int p2, int p3, TearlessGateLevelInfo p4, TearlessGateResidentShopInfo p5)
		: base(TearlessGateResultType.Destination, p1, p2)
	{
		NextLevelGroupConfId = p3;
		NextLevelInfo = p4;
		ResidentShopInfo = p5;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} NextLevelGroupConfId:{NextLevelGroupConfId} NextLevelConfId:{((NextLevelInfo == null) ? (-1) : NextLevelInfo.LevelConfId)}";
	}
}
