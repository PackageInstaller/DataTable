using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;

public class CellBagTag : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellBagTag";
	}

	public void SetTagText(string text)
	{
		scriptObject.DoAction("setTagText", text);
	}
}
