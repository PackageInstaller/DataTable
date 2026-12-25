using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private List<AccumulateSelectCardPhaseInfo> _0024OLA;

	public List<AccumulateSelectCardPhaseInfo> PhaseInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024OLA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OLA = value;
		}
	}

	public AccumulateSelectCardActivityInfo()
	{
		PhaseInfos = new List<AccumulateSelectCardPhaseInfo>();
	}

	public AccumulateSelectCardPhaseInfo _0024ekb(int p1)
	{
		return PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == p1);
	}

	public AccumulateSelectCardMilestoneInfo _0024Ekb(int p1)
	{
		ConfigDataAccumulateSelectCardMilestoneInfo configDataAccumulateSelectCardMilestoneInfo = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardMilestoneInfo(p1);
		if (configDataAccumulateSelectCardMilestoneInfo == null)
		{
			return null;
		}
		int p2 = configDataAccumulateSelectCardMilestoneInfo.RelatedPhaseIdGet();
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in _0024ekb(p2).MilestoneInfos)
		{
			if (milestoneInfo.MilestoneId == p1)
			{
				return milestoneInfo;
			}
		}
		return null;
	}
}
