using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticClientMessageSet : IStatistic
{
	public int stamina_message;

	public int StaminaMessage
	{
		set
		{
			stamina_message = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		stamina_message = vars.GetInt(0);
	}

	public void Clear()
	{
		stamina_message = 0;
	}
}
