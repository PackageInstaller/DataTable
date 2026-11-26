using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageDungeonMaterialParam : UIOptions
{
	public int dungeonMaterialTagId;

	public int dungeonMaterialTypeId;

	public int dungeonMaterialId;

	public bool checkGuide;

	public bool toMaxUnlockTarget;

	public bool blockEscDuringMultipleTeamTransition;

	public override void OnReset()
	{
		base.OnReset();
		dungeonMaterialTagId = 0;
		dungeonMaterialTypeId = 0;
		dungeonMaterialId = 0;
		toMaxUnlockTarget = false;
		blockEscDuringMultipleTeamTransition = false;
	}
}
