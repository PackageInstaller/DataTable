using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGamePlayerRedisInfo
{
	[CompilerGenerated]
	private string _0024VAA;

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	[CompilerGenerated]
	private BotGameBottedInfo _0024wAA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024VAA;
		}
		[CompilerGenerated]
		set
		{
			_0024VAA = value;
		}
	}

	public BotGameBottedInfo BottedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024wAA;
		}
		[CompilerGenerated]
		set
		{
			_0024wAA = value;
		}
	}
}
