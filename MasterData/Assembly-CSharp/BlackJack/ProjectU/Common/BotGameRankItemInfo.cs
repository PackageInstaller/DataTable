using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameRankItemInfo
{
	[CompilerGenerated]
	private string _0024LbA;

	[CompilerGenerated]
	private int _0024mbA;

	[CompilerGenerated]
	private int _0024MbA;

	[CompilerGenerated]
	private int _0024nbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024LbA;
		}
		[CompilerGenerated]
		set
		{
			_0024LbA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024mbA;
		}
		[CompilerGenerated]
		set
		{
			_0024mbA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024MbA;
		}
		[CompilerGenerated]
		set
		{
			_0024MbA = value;
		}
	}

	public int BotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024nbA;
		}
		[CompilerGenerated]
		set
		{
			_0024nbA = value;
		}
	}

	public BotGameRankItemInfo()
	{
		Rank = 0;
		BotPoints = -1;
	}
}
