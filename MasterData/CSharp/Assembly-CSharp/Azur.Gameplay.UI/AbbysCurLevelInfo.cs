using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysCurLevelInfo
{
	public AbyssModeType mode;

	public int levelId;

	public void Reset()
	{
		mode = AbyssModeType.AbyssModeNull;
		levelId = -1;
	}
}
