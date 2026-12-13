using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateEnterHiddenLevelResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateLevelInfo _0024YTA;

	public TearlessGateLevelInfo LevelInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024YTA;
		}
		[CompilerGenerated]
		set
		{
			_0024YTA = value;
		}
	}

	public TearlessGateEnterHiddenLevelResultInfo(TearlessGateLevelInfo _1)
		: base(TearlessGateResultType.EnterHiddenLevel, Grid2D.Null)
	{
		LevelInfo = _1;
	}
}
