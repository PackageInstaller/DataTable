using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageMainEntrustParam : UIOptions
{
	public int groupId;

	public int dungeonEntrustId;

	public bool chekcGuid;

	public bool forbidOpen;

	public override void OnReset()
	{
		groupId = 0;
		dungeonEntrustId = 0;
		chekcGuid = false;
		forbidOpen = false;
	}
}
