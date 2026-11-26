using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleProductInfoDescAccessory : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleProductInfoDesc_accessory";
	}

	public void RefreshProductAccessoryView(int accessoryId)
	{
		scriptObject.DoAction("refreshProductAccessoryView", accessoryId);
	}
}
