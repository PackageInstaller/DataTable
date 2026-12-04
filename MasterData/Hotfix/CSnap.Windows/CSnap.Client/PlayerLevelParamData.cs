using CSnap.UIFramework;

namespace CSnap.Client;

public class PlayerLevelParamData : IParameterData
{
	public int oldLevel;

	public int newLevel;

	public PlayerLevelParamData(int oldLv, int newLv)
	{
		oldLevel = oldLv;
		newLevel = newLv;
	}
}
