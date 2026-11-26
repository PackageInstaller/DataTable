using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellDungeonMaterialStarInfoParam : UIModuleOptions
{
	public string desc;

	public bool complete;

	public string rewardCountStr;

	public string rewardIcon;

	public bool useUIStateController;

	public override void OnReset()
	{
		base.OnReset();
		desc = string.Empty;
		complete = false;
		rewardCountStr = string.Empty;
		rewardIcon = string.Empty;
		useUIStateController = false;
	}
}
