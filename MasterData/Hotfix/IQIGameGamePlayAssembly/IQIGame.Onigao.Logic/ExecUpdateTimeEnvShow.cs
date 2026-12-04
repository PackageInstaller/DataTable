using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecUpdateTimeEnvShow : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		int timeHour = (_config as ExecParamUpdateTimeEnvShow).timeHour;
		if (timeHour < -1)
		{
			PrintParamInvalidError();
			return;
		}
		region.level.ChangeTime(timeHour);
		region.NotifyLevelTimeShowChange(player, timeHour);
	}
}
