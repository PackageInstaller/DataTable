using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameRankItemInfo
{
	[CompilerGenerated]
	private string _0024IbA;

	[CompilerGenerated]
	private int _0024jbA;

	[CompilerGenerated]
	private int _0024JbA;

	[CompilerGenerated]
	private int _0024kbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024IbA;
		}
		[CompilerGenerated]
		set
		{
			_0024IbA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024jbA;
		}
		[CompilerGenerated]
		set
		{
			_0024jbA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024JbA;
		}
		[CompilerGenerated]
		set
		{
			_0024JbA = value;
		}
	}

	public int BotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024kbA;
		}
		[CompilerGenerated]
		set
		{
			_0024kbA = value;
		}
	}

	public BotGameRankItemInfo()
	{
		Rank = 0;
		BotPoints = -1;
	}
}
