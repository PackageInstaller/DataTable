using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateEventResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private int _0024RTA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024RTA;
		}
		[CompilerGenerated]
		set
		{
			_0024RTA = value;
		}
	}

	public TearlessGateEventResultInfo(TearlessGateResultType _1, Grid2D _1, int _1)
		: base(_1, _1)
	{
		EventId = _1;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId}";
	}
}
