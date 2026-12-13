using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TianDiJourneyMilestoneItem_SelfBuildSectRecord : TianDiJourneyMilestoneItem
{
	[CompilerGenerated]
	private int _0024bTA;

	[CompilerGenerated]
	private int _0024BTA;

	[CompilerGenerated]
	private int _0024cTA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024bTA;
		}
		[CompilerGenerated]
		set
		{
			_0024bTA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024BTA;
		}
		[CompilerGenerated]
		set
		{
			_0024BTA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024cTA;
		}
		[CompilerGenerated]
		set
		{
			_0024cTA = value;
		}
	}

	public override bool _0024PDd(TianDiJourneyMilestoneItem _1)
	{
		if (!base._0024PDd(_1))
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

	public override void _0024pDd(TianDiJourneyMilestoneItem _1)
	{
		base._0024pDd(_1);
		if (_1 is TianDiJourneyMilestoneItem_SelfBuildSectRecord tianDiJourneyMilestoneItem_SelfBuildSectRecord)
		{
			SeasonId = tianDiJourneyMilestoneItem_SelfBuildSectRecord.SeasonId;
			Rank = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Rank;
			Score = tianDiJourneyMilestoneItem_SelfBuildSectRecord.Score;
		}
	}
}
