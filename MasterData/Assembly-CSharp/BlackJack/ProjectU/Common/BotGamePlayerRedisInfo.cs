using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGamePlayerRedisInfo
{
	[CompilerGenerated]
	private string _0024YAA;

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	[CompilerGenerated]
	private BotGameBottedInfo _0024zAA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024YAA;
		}
		[CompilerGenerated]
		set
		{
			_0024YAA = value;
		}
	}

	public BotGameBottedInfo BottedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024zAA;
		}
		[CompilerGenerated]
		set
		{
			_0024zAA = value;
		}
	}
}
