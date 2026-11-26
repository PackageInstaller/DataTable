using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class BattlePassLevelUpOptions : UIOptions
{
	public int oldLevel = 1;

	public int newLevel = 1;

	public override void OnReset()
	{
		oldLevel = 1;
		newLevel = 1;
	}
}
