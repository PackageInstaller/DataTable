using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class CellActivityPoint : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellActivityPoint";
	}

	public void SetBool(bool active)
	{
		scriptObject.DoAction("setBool", active, LuaCallMode.Self);
	}

	public void SetOn(bool isOn)
	{
		scriptObject.DoAction("setOn", isOn, LuaCallMode.Self);
	}

	public void Refresh()
	{
		scriptObject.DoAction("refresh");
	}
}
