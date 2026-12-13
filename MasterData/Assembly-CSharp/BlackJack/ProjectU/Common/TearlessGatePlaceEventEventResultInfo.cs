using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGatePlaceEventEventResultInfo : TearlessGateEventResultInfo
{
	[CompilerGenerated]
	private TearlessGateGridInfo _0024TTA;

	public TearlessGateGridInfo PlacedGridInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TTA;
		}
		[CompilerGenerated]
		set
		{
			_0024TTA = value;
		}
	}

	public TearlessGatePlaceEventEventResultInfo(Grid2D _1, int _1, TearlessGateGridInfo _1)
		: base(TearlessGateResultType.PlaceEvent, _1, _1)
	{
		PlacedGridInfo = _1;
	}

	public override string ToString()
	{
		return string.Format("ResultType:{0} Pos:{1} EventId:{2} PlacedGridInfo:{3}", ResultType, Pos.ToString(), EventId, (PlacedGridInfo == null) ? "NotReveal" : PlacedGridInfo.ToString());
	}
}
