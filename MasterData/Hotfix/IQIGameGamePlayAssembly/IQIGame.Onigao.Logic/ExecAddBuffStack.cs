using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecAddBuffStack : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamAddBuffStack execParamAddBuffStack = _config as ExecParamAddBuffStack;
		LevelBuffHostType levelBuffHostType = (LevelBuffHostType)execParamAddBuffStack.hostType;
		int buffCid = execParamAddBuffStack.buffCid;
		int addStack = execParamAddBuffStack.addStack;
		int actualValue = 0;
		if (levelBuffHostType == LevelBuffHostType.Entity && !execParamAddBuffStack.tagOrMcid.TryGetValue(triggerEntity, out actualValue))
		{
			LogicLog.LogError("修改buff堆叠层数出错，参数1为实体，但无法获取到tagOrMcid.");
			return;
		}
		if ((levelBuffHostType == LevelBuffHostType.Player || levelBuffHostType == LevelBuffHostType.AllHeroes || levelBuffHostType == LevelBuffHostType.SingleHero) && player == null)
		{
			LogicLog.LogError("修改buff堆叠层数出错，player == null。buff目标为玩家，队伍，英雄时，必须由玩家主动触发服务。");
			return;
		}
		if (buffCid == 0)
		{
			LogicLog.LogError($"修改buff堆叠层数出错，buffCid非法：{buffCid}");
			return;
		}
		if (addStack == 0)
		{
			LogicLog.LogError($"修改buff堆叠层数出错，addStack非法：{addStack}");
			return;
		}
		if (actualValue == 0 && triggerEntity == null)
		{
			LogicLog.LogError("修改buff堆叠层数出错，仅由实体触发的服务可支持tag==0。");
			return;
		}
		List<BaseLevelFunctionHost> list = ListPool<BaseLevelFunctionHost>.Get();
		List<LevelBuffChangeParam> list2 = ListPool<LevelBuffChangeParam>.Get();
		region.GetBuffHost(levelBuffHostType, player, actualValue, triggerEntity, list);
		for (int i = 0; i < list.Count; i++)
		{
			BaseLevelFunctionHost baseLevelFunctionHost = list.get_Item(i);
			if (baseLevelFunctionHost.AddBuffStack(buffCid, addStack, out var changeSuccessBuff))
			{
				LevelBuffChangeParam item = new LevelBuffChangeParam(levelBuffHostType, baseLevelFunctionHost, LevelBuffOperationType.AddStack, changeSuccessBuff, 0);
				list2.Add(item);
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
