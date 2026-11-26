using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using XLua;

public class CellItemAccess : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellItemAccess";
	}

	public void SetDataContent(LuaTable data)
	{
		scriptObject.DoAction("setDataContent", data);
	}
}
