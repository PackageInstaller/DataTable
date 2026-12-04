using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class ExecStartGuideBattle : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamStartGuideBattle execParamStartGuideBattle = _config as ExecParamStartGuideBattle;
		if (execParamStartGuideBattle.cid == 0)
		{
			LogicLog.LogError("开启假战斗cid是0");
			return;
		}
		if (player == null && region.level.players.Count > 1)
		{
			LogicLog.LogError("假战斗的开启不是由玩家触发，且关卡是多人关卡。");
			return;
		}
		LevelPlayer levelPlayer = ((player == null) ? region.level.GetHostPlayer() : player);
		levelPlayer.region.StartGuideBattle(levelPlayer, execParamStartGuideBattle.cid, execParamStartGuideBattle.conectingLoadingType, triggerEntity);
	}
}
