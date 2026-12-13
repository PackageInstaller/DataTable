using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_ActivityBase : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024eTA;

	[CompilerGenerated]
	private int _0024ETA;

	[CompilerGenerated]
	private int _0024fTA;

	[CompilerGenerated]
	private int _0024FTA;

	public int CompleteRate
	{
		[CompilerGenerated]
		get
		{
			return _0024eTA;
		}
		[CompilerGenerated]
		set
		{
			_0024eTA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024ETA;
		}
		[CompilerGenerated]
		set
		{
			_0024ETA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024fTA;
		}
		[CompilerGenerated]
		set
		{
			_0024fTA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024FTA;
		}
		[CompilerGenerated]
		set
		{
			_0024FTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase)
		{
			CompleteRate = tianDiJourneyMilestoneItem_ActivityBase.CompleteRate;
			Difficulty = tianDiJourneyMilestoneItem_ActivityBase.Difficulty;
			Score = tianDiJourneyMilestoneItem_ActivityBase.Score;
			Rank = tianDiJourneyMilestoneItem_ActivityBase.Rank;
		}
	}
}
