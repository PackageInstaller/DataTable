using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecBattle : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (player == null)
		{
			LogicLog.LogError($"服务{serviceCid}中的战斗执行失败，玩家为空。");
			return;
		}
		if (player.entity.isOccupied)
		{
			LogicLog.LogError($"服务{serviceCid}中的战斗执行运行失败，玩家已处于占用状态：{player.entity.DebugOccupationLog()}。");
			return;
		}
		if (triggerEntity != null && triggerEntity.isOccupied)
		{
			LogicLog.LogError($"服务{serviceCid}中的战斗执行运行失败，实体[mcid: {triggerEntity.entityConfig.id}]已处于占用状态：{triggerEntity.DebugOccupationLog()}。");
			return;
		}
		ExecParamBattle execParamBattle = _config as ExecParamBattle;
		int actualValue = 0;
		if ((!execParamBattle.monsterTeam.TryGetValue(triggerEntity, out actualValue) || actualValue == 0) && triggerEntity != null)
		{
			actualValue = triggerEntity.monsterTeamGroupCid;
		}
		if (actualValue == 0)
		{
			LogicLog.LogError($"开始战斗错误，找不到monster team group的cid。triggering entity id: {triggerEntity?.id}");
			return;
		}
		player.level.CheckSaveInstantly();
		if (triggerEntity != null)
		{
			region.TryStartBattle(player, triggerEntity, (BattleTeamId)execParamBattle.strikeTeam, actualValue);
			return;
		}
		player.entity.OccupiedBy(EntityOccupationStatus.Battle, actualValue, null);
		List<int> list = ListPool<int>.Get();
		list.Add(actualValue);
		region.StartBattle(player, list, (BattleTeamId)execParamBattle.strikeTeam);
		ListPool<int>.Put(list);
	}
}
