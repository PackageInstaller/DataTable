using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecAddOrRemoveBuff : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamAddOrRemoveBuff execParamAddOrRemoveBuff = _config as ExecParamAddOrRemoveBuff;
		if (execParamAddOrRemoveBuff.buffs == null || execParamAddOrRemoveBuff.buffs.Count == 0)
		{
			LogicLog.LogError("添加或移除buff失败，buff列表不能为空。");
			return;
		}
		LevelBuffHostType levelBuffHostType = (LevelBuffHostType)execParamAddOrRemoveBuff.hostType;
		LevelBuffOperationType levelBuffOperationType = (LevelBuffOperationType)execParamAddOrRemoveBuff.opType;
		int actualValue = 0;
		if (levelBuffHostType == LevelBuffHostType.Entity)
		{
			if (!execParamAddOrRemoveBuff.tagOrMcid.TryGetValue(triggerEntity, out actualValue))
			{
				LogicLog.LogError("添加或删除buff出错，参数1为实体，但无法获取到tagOrMcid.");
				return;
			}
			if (actualValue == 0 && triggerEntity == null)
			{
				LogicLog.LogError("添加或删除buff出错，仅由实体触发的服务可支持tag==0。");
				return;
			}
			if (levelBuffOperationType != LevelBuffOperationType.Remove && actualValue == -1)
			{
				LogicLog.LogError("添加或删除buff出错，仅为实体移除buff时支持tag == -1。");
				return;
			}
		}
		if ((levelBuffHostType == LevelBuffHostType.Player || levelBuffHostType == LevelBuffHostType.AllHeroes || levelBuffHostType == LevelBuffHostType.SingleHero) && player == null)
		{
			LogicLog.LogWarning("添加或删除buff异常，找不到触发服务的玩家，推测为实体自行触发（如出生，进入地区，战斗结束等不由玩家直接交互的触发行为）。且配置指定了buff目标为玩家/队伍/英雄，因此无法确定玩家具体是哪一个（关卡兼容多人模式，玩家可能不止一个）。因无法找到特定玩家，默认挂载到房主身上，在多人模式下，默许此操作是不规范的。");
			player = region.level.leaderPlayer;
		}
		if (levelBuffOperationType != LevelBuffOperationType.Add && levelBuffOperationType != LevelBuffOperationType.Remove)
		{
			LogicLog.LogError($"添加或删除buff出错，opType非法：{levelBuffOperationType}");
			return;
		}
		List<BaseLevelFunctionHost> list = ListPool<BaseLevelFunctionHost>.Get();
		List<LevelBuffChangeParam> list2 = ListPool<LevelBuffChangeParam>.Get();
		region.GetBuffHost(levelBuffHostType, player, actualValue, triggerEntity, list);
		if (levelBuffHostType == LevelBuffHostType.AllHeroes)
		{
			levelBuffHostType = LevelBuffHostType.SingleHero;
		}
		for (int i = 0; i < list.Count; i++)
		{
			BaseLevelFunctionHost host = list.get_Item(i);
			for (int j = 0; j < execParamAddOrRemoveBuff.buffs.Count; j++)
			{
				int num = execParamAddOrRemoveBuff.buffs.get_Item(j);
				if (levelBuffOperationType == LevelBuffOperationType.Add)
				{
					LevelBuffOperationType levelBuffOperationType2 = (list.get_Item(i).AddBuff(num, out var changedBuff, out var removeBuffCid) ? LevelBuffOperationType.Add : ((changedBuff != null) ? LevelBuffOperationType.AddStack : LevelBuffOperationType.None));
					if (levelBuffOperationType2 != LevelBuffOperationType.None)
					{
						LevelBuffChangeParam item = new LevelBuffChangeParam(levelBuffHostType, host, levelBuffOperationType2, changedBuff, removeBuffCid);
						list2.Add(item);
					}
				}
				else if (list.get_Item(i).RemoveBuff(num))
				{
					LevelBuffChangeParam item2 = new LevelBuffChangeParam(levelBuffHostType, host, LevelBuffOperationType.Remove, null, num);
					list2.Add(item2);
				}
			}
		}
		if (list2.Count > 0)
		{
			region.NotifyBuffChange(list2);
		}
		ListPool<LevelBuffChangeParam>.Put(list2);
		ListPool<BaseLevelFunctionHost>.Put(list);
	}
}
