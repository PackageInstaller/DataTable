using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleElement : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleRecElement";
	}

	public void InitData(int id)
	{
		if (id != 0)
		{
			scriptObject.DoAction("initBoss", id);
		}
	}
}
