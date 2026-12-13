using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_SelfBuildSectRecord : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024LuA;

	[CompilerGenerated]
	private int _0024muA;

	[CompilerGenerated]
	private int _0024MuA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024LuA;
		}
		[CompilerGenerated]
		set
		{
			_0024LuA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024muA;
		}
		[CompilerGenerated]
		set
		{
			_0024muA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024MuA;
		}
		[CompilerGenerated]
		set
		{
			_0024MuA = value;
		}
	}

	public override bool _0024Rid(TianDiJourneyMilestoneItem _1)
	{
		if (!base._0024Rid(_1))
		{
			return false;
		}
		TianDiJourneyMilestoneItem_SelfBuildSectRecord tianDiJourneyMilestoneItem_SelfBuildSectRecord = (TianDiJourneyMilestoneItem_SelfBuildSectRecord)_1;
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

	public override void _0024rid(TianDiJourneyMilestoneItem _1)
	{
		base._0024rid(_1);
		if (_1 is TianDiJourneyMilestoneItem_SelfBuildSectRecord tianDiJourneyMilestoneItem_SelfBuildSectRecord)
		{
			SeasonId = tianDiJourneyMilestoneItem_SelfBuildSectRecord.SeasonId;
			Rank = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Rank;
			Score = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Score;
		}
	}
}
