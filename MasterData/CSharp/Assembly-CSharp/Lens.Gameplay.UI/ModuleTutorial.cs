using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleTutorial : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleTutorial";
	}

	public void Refresh(ModuleTutorialOptions options)
	{
		scriptObject.DoAction("show", options);
	}
}
