using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public static class AccumulateSelectCardHelper
{
	public static int ReceivableNewRewardDropIdGet(ILBAccumulateSelectCardOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int phaseId = _1._0024eIe();
		List<AccumulateSelectCardPhaseInfo> list = _1._0024CIe();
		if (phaseId == 0)
		{
			phaseId = list.get_Item(list.Count - 1).PhaseId;
		}
		for (int num = list.FindIndex((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2) => accumulateSelectCardPhaseInfo2.PhaseId == phaseId); num >= 0; num--)
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = list.get_Item(num);
			if (_1._0024cIe(accumulateSelectCardPhaseInfo.PhaseId, AccumulateSelectCardReceiveRewardType.PhaseReward, out var _2))
			{
				return accumulateSelectCardPhaseInfo.ConfigData.PhaseReward;
			}
			for (int num2 = accumulateSelectCardPhaseInfo.MilestoneInfos.Count - 1; num2 >= 0; num2--)
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = accumulateSelectCardPhaseInfo.MilestoneInfos.get_Item(num2);
				if (_1._0024cIe(accumulateSelectCardMilestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneReward, out _2))
				{
					return accumulateSelectCardMilestoneInfo.ConfigData.MilestoneReward;
				}
				if (_1._0024cIe(accumulateSelectCardMilestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneNodeReward, out _2))
				{
					RepeatedField<AccumulateSelectCardReward> selectCardRewards = accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards;
					for (int num3 = selectCardRewards.Count - 1; num3 >= 0; num3--)
					{
						if (selectCardRewards.get_Item(num3).SelectCount <= accumulateSelectCardPhaseInfo.PhaseSelectCardCount)
						{
							return accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(num3).DropId;
						}
					}
				}
			}
		}
		return 0;
	}

	public static int ReceivableNewRewardPhaseIdGet(ILBAccumulateSelectCardOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int phaseId = _1._0024eIe();
		List<AccumulateSelectCardPhaseInfo> list = _1._0024CIe();
		if (phaseId == 0)
		{
			phaseId = list.get_Item(list.Count - 1).PhaseId;
		}
		for (int num = list.FindIndex((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2) => accumulateSelectCardPhaseInfo2.PhaseId == phaseId); num >= 0; num--)
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = list.get_Item(num);
			if (_1._0024cIe(accumulateSelectCardPhaseInfo.PhaseId, AccumulateSelectCardReceiveRewardType.PhaseReward, out var _2))
			{
				return accumulateSelectCardPhaseInfo.PhaseId;
			}
			for (int num2 = accumulateSelectCardPhaseInfo.MilestoneInfos.Count - 1; num2 >= 0; num2--)
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = accumulateSelectCardPhaseInfo.MilestoneInfos.get_Item(num2);
				if (_1._0024cIe(accumulateSelectCardMilestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneReward, out _2))
				{
					return accumulateSelectCardPhaseInfo.PhaseId;
				}
				if (_1._0024cIe(accumulateSelectCardMilestoneInfo.MilestoneId, AccumulateSelectCardReceiveRewardType.MilestoneNodeReward, out _2))
				{
					RepeatedField<AccumulateSelectCardReward> selectCardRewards = accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards;
					for (int num3 = selectCardRewards.Count - 1; num3 >= 0; num3--)
					{
						if (selectCardRewards.get_Item(num3).SelectCount <= accumulateSelectCardPhaseInfo.PhaseSelectCardCount)
						{
							return accumulateSelectCardPhaseInfo.PhaseId;
						}
					}
				}
			}
		}
		return 0;
	}
}
