using XLua;

namespace Lens.Gameplay.UI;

public class PlayerExpUpOptions
{
	public int currentLevel;

	public int currentExp;

	public int lastLevel;

	public int lastExp;

	public bool isLevelUp;

	public PlayerExpUpOptions(LuaTable table)
	{
		currentLevel = table.SafeGet<int>("curLv");
		currentExp = table.SafeGet<int>("curExp");
		lastLevel = table.SafeGet<int>("lastLv");
		lastExp = table.SafeGet<int>("lastExp");
		isLevelUp = table.SafeGet<bool>("isLevelUp");
	}
}
