using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_AbysslChallenge : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private bool _0024JUA;

	[CompilerGenerated]
	private int _0024kUA;

	[CompilerGenerated]
	private int _0024KUA;

	[CompilerGenerated]
	private int _0024lUA;

	public bool IsNewHard
	{
		[CompilerGenerated]
		get
		{
			return _0024JUA;
		}
		[CompilerGenerated]
		set
		{
			_0024JUA = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024kUA;
		}
		[CompilerGenerated]
		set
		{
			_0024kUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024KUA;
		}
		[CompilerGenerated]
		set
		{
			_0024KUA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024lUA;
		}
		[CompilerGenerated]
		set
		{
			_0024lUA = value;
		}
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_AbysslChallenge tianDiJourneyMilestoneItem_AbysslChallenge)
		{
			IsNewHard = tianDiJourneyMilestoneItem_AbysslChallenge.IsNewHard;
			Round = tianDiJourneyMilestoneItem_AbysslChallenge.Round;
			Score = tianDiJourneyMilestoneItem_AbysslChallenge.Score;
			Rank = tianDiJourneyMilestoneItem_AbysslChallenge.Rank;
		}
	}
}
