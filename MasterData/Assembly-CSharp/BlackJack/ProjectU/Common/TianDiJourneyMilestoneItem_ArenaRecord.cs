using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_ArenaRecord : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024XtA;

	[CompilerGenerated]
	private int _0024ytA;

	[CompilerGenerated]
	private int _0024YtA;

	[CompilerGenerated]
	private int _0024ztA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024XtA;
		}
		[CompilerGenerated]
		set
		{
			_0024XtA = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024ytA;
		}
		[CompilerGenerated]
		set
		{
			_0024ytA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024YtA;
		}
		[CompilerGenerated]
		set
		{
			_0024YtA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024ztA;
		}
		[CompilerGenerated]
		set
		{
			_0024ztA = value;
		}
	}

	public override bool _0024PDd(TianDiJourneyMilestoneItem _1)
	{
		if (!base._0024PDd(_1))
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

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord)
		{
			SeasonId = tianDiJourneyMilestoneItem_ArenaRecord.SeasonId;
			Round = tianDiJourneyMilestoneItem_ArenaRecord.Round;
			Rank = tianDiJourneyMilestoneItem_ArenaRecord.Rank;
			Score = tianDiJourneyMilestoneItem_ArenaRecord.Score;
		}
	}
}
