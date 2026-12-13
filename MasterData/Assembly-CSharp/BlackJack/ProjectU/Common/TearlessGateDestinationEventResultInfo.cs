using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDestinationEventResultInfo : TearlessGateEventResultInfo
{
	[CompilerGenerated]
	private int _0024HtA;

	[CompilerGenerated]
	private TearlessGateLevelInfo _0024itA;

	[CompilerGenerated]
	private TearlessGateResidentShopInfo _0024ItA;

	public int NextLevelGroupConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024HtA;
		}
		[CompilerGenerated]
		set
		{
			_0024HtA = value;
		}
	}

	public TearlessGateLevelInfo NextLevelInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024itA;
		}
		[CompilerGenerated]
		set
		{
			_0024itA = value;
		}
	}

	public TearlessGateResidentShopInfo ResidentShopInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ItA;
		}
		[CompilerGenerated]
		set
		{
			_0024ItA = value;
		}
	}

	public TearlessGateDestinationEventResultInfo(Grid2D _1, int _1, int _1, TearlessGateLevelInfo _1, TearlessGateResidentShopInfo _1)
		: base(TearlessGateResultType.Destination, _1, _1)
	{
		NextLevelGroupConfId = _1;
		NextLevelInfo = _1;
		ResidentShopInfo = _1;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId} NextLevelGroupConfId:{NextLevelGroupConfId} NextLevelConfId:{((NextLevelInfo == null) ? (-1) : NextLevelInfo.LevelConfId)}";
	}
}
