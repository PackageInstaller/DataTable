using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageWeeklyBossEntrustParam : UIOptions
{
	public int dungeonGroupId;

	public bool isOnlyOne;

	public bool isOpenSingleMode;

	public bool isOpenMultiMode;

	public bool blockEscDuringMultipleTeamTransition;

	public bool chekcGuid;

	public bool openAccessoryBagAfterRestore;

	public override void OnReset()
	{
		dungeonGroupId = 0;
		isOnlyOne = false;
		isOpenSingleMode = false;
		isOpenMultiMode = false;
		blockEscDuringMultipleTeamTransition = false;
		chekcGuid = false;
		openAccessoryBagAfterRestore = false;
	}
}
