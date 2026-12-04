using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecStartStoryDialog : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamStartStoryDialog obj = _config as ExecParamStartStoryDialog;
		int dialogCid = obj.dialogCid;
		bool isGlobal = obj.isGlobal;
		int startCid = obj.startCid;
		if (!isGlobal && player == null)
		{
			LogicLog.LogError("找不到触发对话的玩家，非全局对话必须通过指定玩家触发。");
			return;
		}
		bool flag = true;
		List<LevelPlayer> list = ListPool<LevelPlayer>.Get();
		if (!isGlobal)
		{
			list.Add(player);
		}
		else
		{
			for (int i = 0; i < region.players.Count; i++)
			{
				LevelPlayer item = region.players.get_Item(i);
				list.Add(item);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			LevelPlayer levelPlayer = list.get_Item(j);
			if (levelPlayer.entity.isOccupied)
			{
				LogicLog.LogError("开启对话失败，英雄正被占用。占用状态：" + levelPlayer.entity.DebugOccupationLog());
				flag = false;
				break;
			}
			if (triggerEntity != null && triggerEntity.isOccupied)
			{
				LogicLog.LogError("开启对话失败，实体正被占用。占用状态：" + triggerEntity.DebugOccupationLog());
				flag = false;
				break;
			}
		}
		ListPool<LevelPlayer>.Put(list);
		if (flag)
		{
			if (!isGlobal)
			{
				player.level.CheckSaveInstantly();
				player.entity.OccupiedBy(EntityOccupationStatus.Dialog, startCid, triggerEntity);
				triggerEntity?.OccupiedBy(EntityOccupationStatus.Dialog, startCid, null);
				player.storyDialogCid = dialogCid;
			}
			region.NotifyStartStoryDialog(player, isGlobal, dialogCid, startCid, triggerEntity);
		}
	}
}
