using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StartTowerGameResult
{
	[CompilerGenerated]
	private int _0024fDA;

	[CompilerGenerated]
	private ClimbTowerSingleGameInfo _0024FDA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024fDA;
		}
		[CompilerGenerated]
		set
		{
			_0024fDA = value;
		}
	}

	public ClimbTowerSingleGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FDA;
		}
		[CompilerGenerated]
		set
		{
			_0024FDA = value;
		}
	}
}
