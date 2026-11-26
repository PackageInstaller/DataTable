using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class AreaLevelExpInfoOptions : UIModuleOptions
{
	public int level;

	public int areaType;

	public string expHexColor;

	public string desc;

	public bool isUnLock;

	public override void OnReset()
	{
		base.OnReset();
		level = 0;
		areaType = 0;
		expHexColor = null;
	}
}
