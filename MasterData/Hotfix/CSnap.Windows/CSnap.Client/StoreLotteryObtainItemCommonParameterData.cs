using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class StoreLotteryObtainItemCommonParameterData : IParameterData
{
	public List<RewardData> rewardList;

	public Dictionary<uint, long> convertList;

	public StoreLotteryObtainItemCommonParameterData(List<RewardData> list, Dictionary<uint, long> convertList)
	{
		rewardList = list;
		this.convertList = convertList;
	}
}
