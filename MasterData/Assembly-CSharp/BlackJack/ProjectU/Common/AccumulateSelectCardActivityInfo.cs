using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AccumulateSelectCardActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private List<AccumulateSelectCardPhaseInfo> _0024VlA;

	public List<AccumulateSelectCardPhaseInfo> PhaseInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024VlA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VlA = value;
		}
	}

	public AccumulateSelectCardActivityInfo()
	{
		PhaseInfos = new List<AccumulateSelectCardPhaseInfo>();
	}

	public AccumulateSelectCardPhaseInfo _0024yjb(int _1)
	{
		return PhaseInfos.Find((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == _1);
	}

	public AccumulateSelectCardMilestoneInfo _0024Yjb(int _1)
	{
		ConfigDataAccumulateSelectCardMilestoneInfo configDataAccumulateSelectCardMilestoneInfo = ConfigDataLoader.Instance.GetConfigDataAccumulateSelectCardMilestoneInfo(_1);
		if (configDataAccumulateSelectCardMilestoneInfo == null)
		{
			return null;
		}
		int num = configDataAccumulateSelectCardMilestoneInfo.RelatedPhaseIdGet();
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in _0024yjb(num).MilestoneInfos)
		{
			if (milestoneInfo.MilestoneId == _1)
			{
				return milestoneInfo;
			}
		}
		return null;
	}
}
