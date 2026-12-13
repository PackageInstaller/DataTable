using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_BotGameSeason : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024JTA;

	[CompilerGenerated]
	private int _0024kTA;

	[CompilerGenerated]
	private DateTime _0024KTA;

	[CompilerGenerated]
	private DateTime _0024lTA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024JTA;
		}
		[CompilerGenerated]
		set
		{
			_0024JTA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024kTA;
		}
		[CompilerGenerated]
		set
		{
			_0024kTA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KTA;
		}
		[CompilerGenerated]
		set
		{
			_0024KTA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024lTA;
		}
		[CompilerGenerated]
		set
		{
			_0024lTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_BotGameSeason tianDiJourneyMilestoneItem_BotGameSeason)
		{
			Rank = tianDiJourneyMilestoneItem_BotGameSeason.Rank;
			Score = tianDiJourneyMilestoneItem_BotGameSeason.Score;
			StartTime = tianDiJourneyMilestoneItem_BotGameSeason.StartTime;
			EndTime = tianDiJourneyMilestoneItem_BotGameSeason.EndTime;
		}
	}
}
