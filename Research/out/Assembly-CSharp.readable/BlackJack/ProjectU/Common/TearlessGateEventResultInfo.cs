using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateEventResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private int _0024KuA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024KuA;
		}
		[CompilerGenerated]
		set
		{
			_0024KuA = value;
		}
	}

	public TearlessGateEventResultInfo(TearlessGateResultType p1, Grid2D p2, int p3)
		: base(p1, p2)
	{
		EventId = p3;
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} EventId:{EventId}";
	}
}
