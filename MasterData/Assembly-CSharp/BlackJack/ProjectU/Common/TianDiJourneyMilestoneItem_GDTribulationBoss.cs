using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_GDTribulationBoss : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024SuA;

	[CompilerGenerated]
	private int _0024tuA;

	[CompilerGenerated]
	private DateTime _0024TuA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024SuA;
		}
		[CompilerGenerated]
		set
		{
			_0024SuA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024tuA;
		}
		[CompilerGenerated]
		set
		{
			_0024tuA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TuA;
		}
		[CompilerGenerated]
		set
		{
			_0024TuA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_GDTribulationBoss tianDiJourneyMilestoneItem_GDTribulationBoss)
		{
			Rank = tianDiJourneyMilestoneItem_GDTribulationBoss.Rank;
			Score = tianDiJourneyMilestoneItem_GDTribulationBoss.Score;
			StartTime = tianDiJourneyMilestoneItem_GDTribulationBoss.StartTime;
		}
	}
}
