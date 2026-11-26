using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleActivityBanner : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleActivityBanner";
	}

	public void Init()
	{
		scriptObject.DoAction("initModule");
	}
}
