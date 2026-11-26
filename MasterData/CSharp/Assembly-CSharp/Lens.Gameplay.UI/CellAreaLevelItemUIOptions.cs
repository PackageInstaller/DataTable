using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAreaLevelItemUIOptions : UIModuleOptions
{
	public int level;

	public int areaType;

	public bool isSelected;

	public bool isEmpty;

	public int rewardStatus;

	public override void OnReset()
	{
		base.OnReset();
		level = 0;
		areaType = 0;
		isSelected = false;
		isEmpty = false;
		rewardStatus = 0;
	}
}
