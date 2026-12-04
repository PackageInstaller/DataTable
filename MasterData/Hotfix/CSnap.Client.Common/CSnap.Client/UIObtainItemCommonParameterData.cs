using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class UIObtainItemCommonParameterData : IParameterData
{
	public List<RewardData> rewardList;

	public UIObtainItemCommonParameterData(List<RewardData> list)
	{
		rewardList = list;
	}
}
