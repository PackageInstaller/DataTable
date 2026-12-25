using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameRankItemInfo
{
	[CompilerGenerated]
	private string _0024DBA;

	[CompilerGenerated]
	private int _0024eBA;

	[CompilerGenerated]
	private int _0024EBA;

	[CompilerGenerated]
	private int _0024fBA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024DBA;
		}
		[CompilerGenerated]
		set
		{
			_0024DBA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024eBA;
		}
		[CompilerGenerated]
		set
		{
			_0024eBA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024EBA;
		}
		[CompilerGenerated]
		set
		{
			_0024EBA = value;
		}
	}

	public int BotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024fBA;
		}
		[CompilerGenerated]
		set
		{
			_0024fBA = value;
		}
	}

	public BotGameRankItemInfo()
	{
		Rank = 0;
		BotPoints = -1;
	}
}
