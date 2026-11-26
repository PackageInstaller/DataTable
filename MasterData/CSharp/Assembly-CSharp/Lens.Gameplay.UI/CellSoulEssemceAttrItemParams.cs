using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSoulEssemceAttrItemParams : UIOptions
{
	public string name;

	public string curValue;

	public bool bShowUpValue;

	public string upValue;

	public override void OnReset()
	{
		base.OnReset();
		name = string.Empty;
		curValue = string.Empty;
		bShowUpValue = false;
		upValue = string.Empty;
	}
}
