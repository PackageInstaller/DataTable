using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_BotGameSeason : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024nUA;

	[CompilerGenerated]
	private int _0024NUA;

	[CompilerGenerated]
	private DateTime _0024oUA;

	[CompilerGenerated]
	private DateTime _0024OUA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024nUA;
		}
		[CompilerGenerated]
		set
		{
			_0024nUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024NUA;
		}
		[CompilerGenerated]
		set
		{
			_0024NUA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024oUA;
		}
		[CompilerGenerated]
		set
		{
			_0024oUA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OUA;
		}
		[CompilerGenerated]
		set
		{
			_0024OUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_BotGameSeason tianDiJourneyMilestoneItem_BotGameSeason)
		{
			Rank = tianDiJourneyMilestoneItem_BotGameSeason.Rank;
			Score = tianDiJourneyMilestoneItem_BotGameSeason.Score;
			StartTime = tianDiJourneyMilestoneItem_BotGameSeason.StartTime;
			EndTime = tianDiJourneyMilestoneItem_BotGameSeason.EndTime;
		}
	}
}
