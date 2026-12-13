using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_ActivityBase : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024OuA;

	[CompilerGenerated]
	private int _0024puA;

	[CompilerGenerated]
	private int _0024PuA;

	[CompilerGenerated]
	private int _0024quA;

	public int CompleteRate
	{
		[CompilerGenerated]
		get
		{
			return _0024OuA;
		}
		[CompilerGenerated]
		set
		{
			_0024OuA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024puA;
		}
		[CompilerGenerated]
		set
		{
			_0024puA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024PuA;
		}
		[CompilerGenerated]
		set
		{
			_0024PuA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024quA;
		}
		[CompilerGenerated]
		set
		{
			_0024quA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase)
		{
			CompleteRate = tianDiJourneyMilestoneItem_ActivityBase.CompleteRate;
			Difficulty = tianDiJourneyMilestoneItem_ActivityBase.Difficulty;
			Score = tianDiJourneyMilestoneItem_ActivityBase.Score;
			Rank = tianDiJourneyMilestoneItem_ActivityBase.Rank;
		}
	}
}
