using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticRedirect : IStatistic
{
	public int news_id;

	public int news_type;

	public string news_link;

	public int scene_id;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		news_id = vars.GetInt(0);
		news_type = vars.GetInt(1);
		news_link = vars.GetString(2);
		scene_id = vars.GetInt(3);
		custom_data = vars.GetString(4);
	}

	public void Clear()
	{
		news_id = 0;
		news_type = 0;
		news_link = null;
		scene_id = 0;
		custom_data = null;
	}
}
