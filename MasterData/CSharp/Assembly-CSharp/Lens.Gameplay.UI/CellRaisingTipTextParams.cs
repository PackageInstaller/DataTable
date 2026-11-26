using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRaisingTipTextParams : UIModuleOptions
{
	public string txtTitle;

	public string txtDesc;

	public override void OnReset()
	{
		txtTitle = null;
		txtDesc = null;
	}
}
