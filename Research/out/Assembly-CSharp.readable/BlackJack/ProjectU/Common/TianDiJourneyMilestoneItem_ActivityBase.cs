using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_ActivityBase : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024HUA;

	[CompilerGenerated]
	private int _0024iUA;

	[CompilerGenerated]
	private int _0024IUA;

	[CompilerGenerated]
	private int _0024jUA;

	public int CompleteRate
	{
		[CompilerGenerated]
		get
		{
			return _0024HUA;
		}
		[CompilerGenerated]
		set
		{
			_0024HUA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024iUA;
		}
		[CompilerGenerated]
		set
		{
			_0024iUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024IUA;
		}
		[CompilerGenerated]
		set
		{
			_0024IUA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024jUA;
		}
		[CompilerGenerated]
		set
		{
			_0024jUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase)
		{
			CompleteRate = tianDiJourneyMilestoneItem_ActivityBase.CompleteRate;
			Difficulty = tianDiJourneyMilestoneItem_ActivityBase.Difficulty;
			Score = tianDiJourneyMilestoneItem_ActivityBase.Score;
			Rank = tianDiJourneyMilestoneItem_ActivityBase.Rank;
		}
	}
}
