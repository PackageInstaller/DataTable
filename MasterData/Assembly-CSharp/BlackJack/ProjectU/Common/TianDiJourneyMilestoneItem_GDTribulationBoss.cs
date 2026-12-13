using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_GDTribulationBoss : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024iTA;

	[CompilerGenerated]
	private int _0024ITA;

	[CompilerGenerated]
	private DateTime _0024jTA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024iTA;
		}
		[CompilerGenerated]
		set
		{
			_0024iTA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024ITA;
		}
		[CompilerGenerated]
		set
		{
			_0024ITA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jTA;
		}
		[CompilerGenerated]
		set
		{
			_0024jTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_GDTribulationBoss tianDiJourneyMilestoneItem_GDTribulationBoss)
		{
			Rank = tianDiJourneyMilestoneItem_GDTribulationBoss.Rank;
			Score = tianDiJourneyMilestoneItem_GDTribulationBoss.Score;
			StartTime = tianDiJourneyMilestoneItem_GDTribulationBoss.StartTime;
		}
	}
}
