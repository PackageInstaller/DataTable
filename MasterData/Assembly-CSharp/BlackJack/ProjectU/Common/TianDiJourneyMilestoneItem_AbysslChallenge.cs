using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_AbysslChallenge : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private bool _0024QuA;

	[CompilerGenerated]
	private int _0024ruA;

	[CompilerGenerated]
	private int _0024RuA;

	[CompilerGenerated]
	private int _0024suA;

	public bool IsNewHard
	{
		[CompilerGenerated]
		get
		{
			return _0024QuA;
		}
		[CompilerGenerated]
		set
		{
			_0024QuA = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024ruA;
		}
		[CompilerGenerated]
		set
		{
			_0024ruA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024RuA;
		}
		[CompilerGenerated]
		set
		{
			_0024RuA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024suA;
		}
		[CompilerGenerated]
		set
		{
			_0024suA = value;
		}
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_AbysslChallenge tianDiJourneyMilestoneItem_AbysslChallenge)
		{
			IsNewHard = tianDiJourneyMilestoneItem_AbysslChallenge.IsNewHard;
			Round = tianDiJourneyMilestoneItem_AbysslChallenge.Round;
			Score = tianDiJourneyMilestoneItem_AbysslChallenge.Score;
			Rank = tianDiJourneyMilestoneItem_AbysslChallenge.Rank;
		}
	}
}
