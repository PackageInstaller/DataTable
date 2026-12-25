using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateEnterHiddenLevelResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateLevelInfo _0024RuA;

	public TearlessGateLevelInfo LevelInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024RuA;
		}
		[CompilerGenerated]
		set
		{
			_0024RuA = value;
		}
	}

	public TearlessGateEnterHiddenLevelResultInfo(TearlessGateLevelInfo p1)
		: base(TearlessGateResultType.EnterHiddenLevel, Grid2D.Null)
	{
		LevelInfo = p1;
	}
}
