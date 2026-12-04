using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecStartMiniGame : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (player == null)
		{
			LogicLog.LogError("Error：player == null，小游戏必须由玩家触发");
			return;
		}
		ExecParamStartMiniGame execParamStartMiniGame = _config as ExecParamStartMiniGame;
		region.NotifyStartMiniGame(player, (MiniGameType)execParamStartMiniGame.type, execParamStartMiniGame.cid);
	}
}
