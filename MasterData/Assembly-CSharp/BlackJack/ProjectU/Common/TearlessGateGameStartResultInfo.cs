using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateGameStartResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private TearlessGateGameInfo _0024NtA;

	public TearlessGateGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NtA;
		}
		[CompilerGenerated]
		set
		{
			_0024NtA = value;
		}
	}

	public TearlessGateGameStartResultInfo(TearlessGateGameInfo _1)
		: base(TearlessGateResultType.GameStart, Grid2D.Null)
	{
		GameInfo = _1;
	}
}
