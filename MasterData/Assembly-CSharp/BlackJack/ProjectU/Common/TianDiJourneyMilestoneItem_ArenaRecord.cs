using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_ArenaRecord : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024bUA;

	[CompilerGenerated]
	private int _0024BUA;

	[CompilerGenerated]
	private int _0024cUA;

	[CompilerGenerated]
	private int _0024CUA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024bUA;
		}
		[CompilerGenerated]
		set
		{
			_0024bUA = value;
		}
	}

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024BUA;
		}
		[CompilerGenerated]
		set
		{
			_0024BUA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024cUA;
		}
		[CompilerGenerated]
		set
		{
			_0024cUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024CUA;
		}
		[CompilerGenerated]
		set
		{
			_0024CUA = value;
		}
	}

	public override bool _0024Tjd(TianDiJourneyMilestoneItem p1)
	{
		if (!base._0024Tjd(p1))
		{
			return false;
		}
		if (!(p1 is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord))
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

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord)
		{
			SeasonId = tianDiJourneyMilestoneItem_ArenaRecord.SeasonId;
			Round = tianDiJourneyMilestoneItem_ArenaRecord.Round;
			Rank = tianDiJourneyMilestoneItem_ArenaRecord.Rank;
			Score = tianDiJourneyMilestoneItem_ArenaRecord.Score;
		}
	}
}
