using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StartTowerGameResult
{
	[CompilerGenerated]
	private int _0024aeA;

	[CompilerGenerated]
	private ClimbTowerSingleGameInfo _0024AeA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024aeA;
		}
		[CompilerGenerated]
		set
		{
			_0024aeA = value;
		}
	}

	public ClimbTowerSingleGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024AeA;
		}
		[CompilerGenerated]
		set
		{
			_0024AeA = value;
		}
	}
}
