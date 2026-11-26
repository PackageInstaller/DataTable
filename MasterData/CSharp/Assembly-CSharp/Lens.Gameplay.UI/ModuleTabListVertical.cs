using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleTabListVertical : UILuaModule
{
	public class ModuleTabListVerticalParams : UIOptions
	{
		public override void OnReset()
		{
			base.OnReset();
		}
	}

	public override void SetUiName()
	{
		uiName = "ModuleTabListVertical";
	}
}
