using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamStarItemParam : UIModuleOptions
{
	public string desc;

	public bool complete;

	public string rewardCountStr;

	public string rewardIcon;

	public override void OnReset()
	{
		base.OnReset();
		desc = string.Empty;
		complete = false;
		rewardCountStr = string.Empty;
		rewardIcon = string.Empty;
	}
}
