using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class LotteryRewardDrawParamData : IParameterData
{
	public int lotteryId;

	public List<int> rewards;

	public LotteryRewardDrawParamData(int id, List<int> list)
	{
		lotteryId = id;
		rewards = list;
	}
}
