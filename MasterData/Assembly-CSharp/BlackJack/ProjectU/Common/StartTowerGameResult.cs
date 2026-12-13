using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StartTowerGameResult
{
	[CompilerGenerated]
	private int _0024iDA;

	[CompilerGenerated]
	private ClimbTowerSingleGameInfo _0024IDA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024iDA;
		}
		[CompilerGenerated]
		set
		{
			_0024iDA = value;
		}
	}

	public ClimbTowerSingleGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IDA;
		}
		[CompilerGenerated]
		set
		{
			_0024IDA = value;
		}
	}
}
