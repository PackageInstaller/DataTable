using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecRemovePortableItem : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (player == null)
		{
			LogicLog.LogError($"删除快捷道具执行错误。找不到玩家。可能由非玩家触发的服务运行。服务：{serviceCid}");
			return;
		}
		ExecParamRemovePortableItem execParamRemovePortableItem = _config as ExecParamRemovePortableItem;
		if (TableCenter.item.Get(execParamRemovePortableItem.itemCid).Type != ItemType.Portable)
		{
			LogicLog.LogError($"删除快捷道具执行错误。道具不是快捷道具。cid：{execParamRemovePortableItem.itemCid}");
			return;
		}
		List<LogicItemData> list = ListPool<LogicItemData>.Get();
		foreach (KeyValuePair<long, LogicItemData> item in player.logicPlayer.items)
		{
			if (item.Value.cid == execParamRemovePortableItem.itemCid)
			{
				list.Add(item.Value);
			}
		}
		if (list.Count > 0)
		{
			LogicItemModule.Instance.RemoveItems(player.logicPlayer, list, 10009);
		}
		ListPool<LogicItemData>.Put(list);
	}
}
