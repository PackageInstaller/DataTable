using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticColorSet : IStatistic
{
	public int brightness;

	public int saturation;

	public int contrast;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		brightness = vars.GetInt(0);
		saturation = vars.GetInt(1);
		contrast = vars.GetInt(2);
		custom_data = vars.GetString(3);
	}

	public void Clear()
	{
		brightness = 0;
		saturation = 0;
		contrast = 0;
		custom_data = null;
	}
}
