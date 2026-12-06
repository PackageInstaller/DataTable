using GameLogic.Data;

namespace GameLogic.GameModules.PlayerModule;

public class BattleTarget
{
	public ExtraTarget type;

	public GameData_BattleTarget data;

	public int counter;

	public void Reset()
	{
		type = ExtraTarget.None;
		data = null;
		counter = 0;
	}
}
