using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGamePlayerRedisInfo
{
	[CompilerGenerated]
	private string _0024QbA;

	public BotGameDisplayInfo DisplayInfo = new BotGameDisplayInfo();

	[CompilerGenerated]
	private BotGameBottedInfo _0024rbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024QbA;
		}
		[CompilerGenerated]
		set
		{
			_0024QbA = value;
		}
	}

	public BotGameBottedInfo BottedInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rbA;
		}
		[CompilerGenerated]
		set
		{
			_0024rbA = value;
		}
	}
}
