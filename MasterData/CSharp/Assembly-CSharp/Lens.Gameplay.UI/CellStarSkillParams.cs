using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellStarSkillParams : UIOptions
{
	public int skillId;

	public int addLevel;

	public ulong heroGuid;

	public int slot;

	public int currentLevel;

	public override void OnReset()
	{
		skillId = 0;
		addLevel = 0;
		heroGuid = 0uL;
		slot = 0;
		currentLevel = 0;
	}
}
