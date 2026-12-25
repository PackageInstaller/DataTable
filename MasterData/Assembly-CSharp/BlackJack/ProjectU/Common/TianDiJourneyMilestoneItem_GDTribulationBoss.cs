using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_GDTribulationBoss : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024LUA;

	[CompilerGenerated]
	private int _0024mUA;

	[CompilerGenerated]
	private DateTime _0024MUA;

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024LUA;
		}
		[CompilerGenerated]
		set
		{
			_0024LUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024mUA;
		}
		[CompilerGenerated]
		set
		{
			_0024mUA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MUA;
		}
		[CompilerGenerated]
		set
		{
			_0024MUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_GDTribulationBoss tianDiJourneyMilestoneItem_GDTribulationBoss)
		{
			Rank = tianDiJourneyMilestoneItem_GDTribulationBoss.Rank;
			Score = tianDiJourneyMilestoneItem_GDTribulationBoss.Score;
			StartTime = tianDiJourneyMilestoneItem_GDTribulationBoss.StartTime;
		}
	}
}
