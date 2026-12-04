using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecAddItem : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamAddItem execParamAddItem = _config as ExecParamAddItem;
		if (execParamAddItem.items == null || execParamAddItem.items.Count <= 0)
		{
			LogicLog.LogError("添加道具执行参数不包含任何道具。");
			return;
		}
		foreach (ItemCidNumPair item in execParamAddItem.items)
		{
			if (!TableCenter.item.Get(item.cid).LevelOnly)
			{
				LogicLog.LogError("添加道具执行只能添加关卡道具。");
				return;
			}
		}
		List<int> list = ListPool<int>.Get();
		foreach (ItemCidNumPair item2 in execParamAddItem.items)
		{
			list.Add(item2.cid);
			list.Add(item2.num);
		}
		LogicItemModule.Instance.AddItem(player.logicPlayer, list, 10007);
		ListPool<int>.Put(list);
	}
}
