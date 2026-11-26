using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class PageRandomChestRewardParams : UIOptions
{
	public int spawnerId;

	public int worldMapId;

	public EntityHandle worldEntityHandle;

	public override void OnReset()
	{
		base.OnReset();
		spawnerId = 0;
		worldMapId = 0;
		worldEntityHandle = null;
	}
}
