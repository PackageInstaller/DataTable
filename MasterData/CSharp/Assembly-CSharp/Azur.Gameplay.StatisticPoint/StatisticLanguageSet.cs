using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticLanguageSet : IStatistic
{
	public int dubbing_language;

	public int text_language;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		dubbing_language = vars.GetInt(0);
		text_language = vars.GetInt(1);
		custom_data = vars.GetString(2);
	}

	public void Clear()
	{
		dubbing_language = 0;
		text_language = 0;
		custom_data = null;
	}
}
