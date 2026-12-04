using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecEnableQuickBar : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (!(_config is ExecParamEnableQuickBar execParamEnableQuickBar))
		{
			LogicLog.LogError("config is null.");
		}
		else
		{
			player.isQuickBarDisabled = execParamEnableQuickBar.isEnabled;
		}
	}
}
