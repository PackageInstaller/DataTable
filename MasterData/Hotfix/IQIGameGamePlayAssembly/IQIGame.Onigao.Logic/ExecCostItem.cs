using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecCostItem : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamCostItem execParamCostItem = _config as ExecParamCostItem;
		if (execParamCostItem.items == null || execParamCostItem.items.Count <= 0)
		{
			LogicLog.LogError("消耗道具执行参数不包含任何道具。");
			return;
		}
		foreach (ItemCidNumPair item in execParamCostItem.items)
		{
			if (!TableCenter.item.Get(item.cid).LevelOnly)
			{
				LogicLog.LogError("消耗道具执行只能消耗关卡道具。");
				return;
			}
		}
		List<int> list = ListPool<int>.Get();
		foreach (ItemCidNumPair item2 in execParamCostItem.items)
		{
			int itemCount = LogicItemModule.Instance.GetItemCount(player.logicPlayer, item2.cid);
			if (item2.num > 0)
			{
				if (itemCount < item2.num)
				{
					LogicLog.LogError($"扣除道具失败。道具 {item2.cid} 持有数量是：{itemCount}，少于需要扣除的数量：{item2.num}");
					return;
				}
				list.Add(item2.cid);
				list.Add(item2.num);
				continue;
			}
			if (item2.num == -1)
			{
				if (itemCount != 0)
				{
					list.Add(item2.cid);
					list.Add(itemCount);
				}
				continue;
			}
			LogicLog.LogError($"扣除道具失败。道具 {item2.cid} 扣除数量非法：{item2.num}");
			return;
		}
		LogicItemModule.Instance.CostItem(player.logicPlayer, list, 10009);
		ListPool<int>.Put(list);
	}
}
