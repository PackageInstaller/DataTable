using GameLogic.Data;

namespace GameLogic.GameModules.PlayerModule;

public struct PasterData(int get, GameData_Item data)
{
	public int isGet = get;

	public GameData_Item itemData = data;
}
