using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeWeather : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeWeather execParamChangeWeather = _config as ExecParamChangeWeather;
		region.SetWeather(execParamChangeWeather.id, execParamChangeWeather.type);
	}
}
