using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_ArenaRecord : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024iuA;

	[CompilerGenerated]
	private int _0024IuA;

	[CompilerGenerated]
	private int _0024juA;

	[CompilerGenerated]
	private int _0024JuA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024iuA;
		}
		[CompilerGenerated]
		set
		{
			_0024iuA = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024IuA;
		}
		[CompilerGenerated]
		set
		{
			_0024IuA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024juA;
		}
		[CompilerGenerated]
		set
		{
			_0024juA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024JuA;
		}
		[CompilerGenerated]
		set
		{
			_0024JuA = value;
		}
	}

	public override bool _0024Rid(TianDiJourneyMilestoneItem _1)
	{
		if (!base._0024Rid(_1))
		{
			return false;
		}
		if (!(_1 is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord))
		{
			return false;
		}
		if (SeasonId != tianDiJourneyMilestoneItem_ArenaRecord.SeasonId)
		{
			return false;
		}
		if (Round != tianDiJourneyMilestoneItem_ArenaRecord.Round)
		{
			return false;
		}
		return true;
	}

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord)
		{
			SeasonId = tianDiJourneyMilestoneItem_ArenaRecord.SeasonId;
			Round = tianDiJourneyMilestoneItem_ArenaRecord.Round;
			Rank = tianDiJourneyMilestoneItem_ArenaRecord.Rank;
			Score = tianDiJourneyMilestoneItem_ArenaRecord.Score;
		}
	}
}
