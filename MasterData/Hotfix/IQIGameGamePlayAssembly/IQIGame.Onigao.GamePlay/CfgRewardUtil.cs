using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class CfgRewardUtil
{
	public static void FillValidRewardPairs(IReadOnlyList<int> rewards, List<int> result)
	{
		result.Clear();
		if (rewards == null)
		{
			return;
		}
		for (int i = 0; i + 1 < rewards.Count; i += 2)
		{
			int num = rewards.get_Item(i);
			int num2 = rewards.get_Item(i + 1);
			CfgItem cfgItem = TableCenter.item.Get(num);
			if (num > 0 && num2 > 0 && cfgItem.IsVisible)
			{
				result.Add(num);
				result.Add(num2);
			}
		}
	}
}
