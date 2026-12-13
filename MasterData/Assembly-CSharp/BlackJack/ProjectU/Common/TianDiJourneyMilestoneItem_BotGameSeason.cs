using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_BotGameSeason : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024uuA;

	[CompilerGenerated]
	private int _0024UuA;

	[CompilerGenerated]
	private DateTime _0024vuA;

	[CompilerGenerated]
	private DateTime _0024VuA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024uuA;
		}
		[CompilerGenerated]
		set
		{
			_0024uuA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024UuA;
		}
		[CompilerGenerated]
		set
		{
			_0024UuA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vuA;
		}
		[CompilerGenerated]
		set
		{
			_0024vuA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024VuA;
		}
		[CompilerGenerated]
		set
		{
			_0024VuA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_BotGameSeason tianDiJourneyMilestoneItem_BotGameSeason)
		{
			Rank = tianDiJourneyMilestoneItem_BotGameSeason.Rank;
			Score = tianDiJourneyMilestoneItem_BotGameSeason.Score;
			StartTime = tianDiJourneyMilestoneItem_BotGameSeason.StartTime;
			EndTime = tianDiJourneyMilestoneItem_BotGameSeason.EndTime;
		}
	}
}
