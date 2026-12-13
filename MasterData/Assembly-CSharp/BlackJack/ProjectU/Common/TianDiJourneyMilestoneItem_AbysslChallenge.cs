using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_AbysslChallenge : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private bool _0024gTA;

	[CompilerGenerated]
	private int _0024GTA;

	[CompilerGenerated]
	private int _0024hTA;

	[CompilerGenerated]
	private int _0024HTA;

	public bool IsNewHard
	{
		[CompilerGenerated]
		get
		{
			return _0024gTA;
		}
		[CompilerGenerated]
		set
		{
			_0024gTA = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024GTA;
		}
		[CompilerGenerated]
		set
		{
			_0024GTA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024hTA;
		}
		[CompilerGenerated]
		set
		{
			_0024hTA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024HTA;
		}
		[CompilerGenerated]
		set
		{
			_0024HTA = value;
		}
	}

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_AbysslChallenge tianDiJourneyMilestoneItem_AbysslChallenge)
		{
			IsNewHard = tianDiJourneyMilestoneItem_AbysslChallenge.IsNewHard;
			Round = tianDiJourneyMilestoneItem_AbysslChallenge.Round;
			Score = tianDiJourneyMilestoneItem_AbysslChallenge.Score;
			Rank = tianDiJourneyMilestoneItem_AbysslChallenge.Rank;
		}
	}
}
