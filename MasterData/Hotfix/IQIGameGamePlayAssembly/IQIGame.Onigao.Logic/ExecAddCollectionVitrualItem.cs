using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecAddCollectionVitrualItem : BaseServiceExecution
{
	private static int itemTypeCount = Enum.GetValues(typeof(RegionEntityCollectType)).Length;

	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamAddCollectionVirtualItem execParamAddCollectionVirtualItem = _config as ExecParamAddCollectionVirtualItem;
		if (execParamAddCollectionVirtualItem.index < 0 || execParamAddCollectionVirtualItem.index >= itemTypeCount)
		{
			LogicLog.Log(string.Format("{0} 参数 index 非法: {1}.", "ExecAddCollectionVitrualItem", execParamAddCollectionVirtualItem.index));
			return;
		}
		if (execParamAddCollectionVirtualItem.count <= 0)
		{
			LogicLog.Log(string.Format("{0} 参数 count 非法: {1}.", "ExecAddCollectionVitrualItem", execParamAddCollectionVirtualItem.count));
			return;
		}
		int item = region.CfgRegionInstance.EntityCollectItem.get_Item(execParamAddCollectionVirtualItem.index);
		List<int> list = ListPool<int>.Get();
		list.Add(item);
		list.Add(execParamAddCollectionVirtualItem.count);
		LogicItemModule.Instance.AddItem(player.logicPlayer, list, 10007);
		ListPool<int>.Put(list);
	}
}
