using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_SelfBuildSectRecord : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024EUA;

	[CompilerGenerated]
	private int _0024fUA;

	[CompilerGenerated]
	private int _0024FUA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024EUA;
		}
		[CompilerGenerated]
		set
		{
			_0024EUA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024fUA;
		}
		[CompilerGenerated]
		set
		{
			_0024fUA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024FUA;
		}
		[CompilerGenerated]
		set
		{
			_0024FUA = value;
		}
	}

	public override bool _0024Tjd(TianDiJourneyMilestoneItem p1)
	{
		if (!base._0024Tjd(p1))
		{
			return false;
		}
		TianDiJourneyMilestoneItem_SelfBuildSectRecord tianDiJourneyMilestoneItem_SelfBuildSectRecord = (TianDiJourneyMilestoneItem_SelfBuildSectRecord)p1;
		if (tianDiJourneyMilestoneItem_SelfBuildSectRecord == null)
		{
			return false;
		}
		if (SeasonId != tianDiJourneyMilestoneItem_SelfBuildSectRecord.SeasonId)
		{
			return false;
		}
		return true;
	}

	public override void _0024tjd(TianDiJourneyMilestoneItem p1)
	{
		base._0024tjd(p1);
		if (p1 is TianDiJourneyMilestoneItem_SelfBuildSectRecord tianDiJourneyMilestoneItem_SelfBuildSectRecord)
		{
			SeasonId = tianDiJourneyMilestoneItem_SelfBuildSectRecord.SeasonId;
			Rank = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Rank;
			Score = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Score;
		}
	}
}
