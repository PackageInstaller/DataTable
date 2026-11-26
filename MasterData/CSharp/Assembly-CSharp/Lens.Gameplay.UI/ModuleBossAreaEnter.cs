using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleBossAreaEnter : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleBossAreaEnter";
	}

	public override void Created()
	{
		scriptObject.Set("options", options);
		base.Created();
	}

	public override void OnShow()
	{
		scriptObject.Set("isShow", value: true);
		luaShow?.Action(scriptObject, options);
		luaShowModules?.Action(scriptObject);
	}
}
