using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAreaLevelUnlockOptions : UIModuleOptions
{
	public int skillId;

	public string desc;

	public bool isUnLock;

	public override void OnReset()
	{
		base.OnReset();
		skillId = 0;
		desc = "";
		isUnLock = false;
	}
}
