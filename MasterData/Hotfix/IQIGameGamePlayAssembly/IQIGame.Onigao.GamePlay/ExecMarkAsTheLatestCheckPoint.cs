using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class ExecMarkAsTheLatestCheckPoint : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (player == null && (region == null || region.level.players.Count > 1))
		{
			LogicLog.LogError("执行[ExecMarkAsTheLatestCheckPoint]触发出错，不是由玩家触发，多人模式无法找到确定玩家。");
			return;
		}
		if (!(_config as ExecParamMarkAsTheLatestCheckPoint).tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid。");
			return;
		}
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (levelEntity == null)
		{
			LogicLog.LogError($"根据tagOrMcid {actualValue} 找不到实体。");
		}
		else if (!levelEntity.isCheckPoint)
		{
			LogicLog.LogError($"实体无法被标记为最近存档点，因为它不是存档点。region: {region.CfgRegionInstance.Id}, mcid：{levelEntity.mcid}");
		}
		else if (levelEntity.isCheckPointActive)
		{
			if (player == null)
			{
				player = region.level.GetHostPlayer();
			}
			if (player == null)
			{
				LogicLog.LogError("执行[ExecMarkAsTheLatestCheckPoint]触发出错，不是由玩家触发，且找不到房主。");
			}
			else
			{
				player.latestCheckPoints.set_Item(region.CfgRegionInstance.Id, levelEntity);
			}
		}
	}
}
