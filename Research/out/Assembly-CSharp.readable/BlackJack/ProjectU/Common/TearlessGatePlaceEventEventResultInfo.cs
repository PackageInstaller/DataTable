using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGatePlaceEventEventResultInfo : TearlessGateEventResultInfo
{
	[CompilerGenerated]
	private TearlessGateGridInfo _0024MuA;

	public TearlessGateGridInfo PlacedGridInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024MuA;
		}
		[CompilerGenerated]
		set
		{
			_0024MuA = value;
		}
	}

	public TearlessGatePlaceEventEventResultInfo(Grid2D p1, int p2, TearlessGateGridInfo p3)
		: base(TearlessGateResultType.PlaceEvent, p1, p2)
	{
		PlacedGridInfo = p3;
	}

	public override string ToString()
	{
		return string.Format("ResultType:{0} Pos:{1} EventId:{2} PlacedGridInfo:{3}", ResultType, Pos.ToString(), EventId, (PlacedGridInfo == null) ? "NotReveal" : PlacedGridInfo.ToString());
	}
}
