using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecDrop : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamDrop execParamDrop = _config as ExecParamDrop;
		if (execParamDrop.isOneTime && triggerEntity == null)
		{
			LogicLog.LogError("配置错误，掉落执行配置了一次性掉落，但该执行并非通过实体触发，一次性掉落此处不会生效。");
		}
		if (execParamDrop.isOneTime && triggerEntity != null && region.level.IsDroppedEntity(triggerEntity.entityConfig.id))
		{
			LogicLog.LogWarning($"实体[{triggerEntity.entityConfig.id}]掉落失败，已经获取过掉落了");
			return;
		}
		int num = execParamDrop.cid;
		if (num <= 0 && execParamDrop.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			num = actualValue;
		}
		if (num <= 0)
		{
			LogicLog.LogError($"掉落执行id的cid参数不合法：{num}");
			return;
		}
		List<RawItemData> list = LogicDropModule.Instance.Drop(player, num);
		if (list.Count > 0)
		{
			foreach (RawItemData item in list)
			{
				CfgItem cfgItem = TableCenter.item.Get(item.cid);
				if (!execParamDrop.isOneTime && !cfgItem.LevelOnly)
				{
					LogicLog.LogError($"非一次性掉落只能掉落关卡道具。triggerEntity = {triggerEntity?.entityConfig.id}, dropId = {num}, levelId = {player.level.cfgLevel.Id}, itemId = {cfgItem.Id}");
					return;
				}
			}
			List<int> list2 = ListPool<int>.Get();
			foreach (RawItemData item2 in list)
			{
				list2.Add(item2.cid);
				list2.Add(item2.num);
			}
			LogicItemModule.Instance.AddItem(player.logicPlayer, list2, 10001);
			region.NotifyDrop(player, triggerEntity, list);
			ListPool<int>.Put(list2);
		}
		if (execParamDrop.isOneTime && triggerEntity != null)
		{
			region.level.SyncDroppedEntity(player, triggerEntity.entityConfig.id);
		}
	}
}
