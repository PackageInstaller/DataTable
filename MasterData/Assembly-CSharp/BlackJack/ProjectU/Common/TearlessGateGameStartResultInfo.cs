using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateGameStartResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateGameInfo _0024ruA;

	public TearlessGateGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ruA;
		}
		[CompilerGenerated]
		set
		{
			_0024ruA = value;
		}
	}

	public TearlessGateGameStartResultInfo(TearlessGateGameInfo p1)
		: base(TearlessGateResultType.GameStart, Grid2D.Null)
	{
		GameInfo = p1;
	}
}
